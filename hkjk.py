import torch
import torchvision.transforms as transforms
import torchvision.models as models
import torch.nn as nn
import torch.optim as optim
import matplotlib.pyplot as plt
from sklearn.metrics import confusion_matrix
import seaborn as sns
from PIL import Image
from torchvision.datasets import ImageFolder
from torch.utils.data import DataLoader, random_split
from torch.optim.lr_scheduler import SequentialLR, LinearLR, CosineAnnealingLR
import time
from datetime import timedelta
import numpy as np
import os


# Path where your dataset is stored (game images organized in folders)
image_dir = r"G:\\My Drive\\IGDBdataset"


def custom_loader(path):
    with Image.open(path) as img:
        return img.convert("RGB")


# Define transformations
transform = transforms.Compose([
    transforms.Resize((224, 224)),
    transforms.ColorJitter(brightness=0.1, contrast=0.05, saturation=0.03, hue=0.05),
    transforms.Grayscale(num_output_channels=3),
    transforms.RandomHorizontalFlip(p=0.5),
    transforms.RandomRotation(degrees=5),
    transforms.RandomAffine(degrees=5, translate=(0.05, 0.05), scale=(0.95, 1.05)),
    # transforms.RandomAdjustSharpness(sharpness_factor=2),
    transforms.ToTensor(),
    transforms.Normalize(mean=[0.485, 0.456, 0.406], std=[0.229, 0.224, 0.225]),
    transforms.RandomErasing(p=0.1, scale=(0.02, 0.1)),

])

# Load dataset
dataset = ImageFolder(root=image_dir, transform=transform, loader=custom_loader)

# Split dataset
train_size = int(0.8 * len(dataset))
val_size = len(dataset) - train_size
train_dataset, val_dataset = random_split(dataset, [train_size, val_size])

# Create DataLoaders
train_loader = DataLoader(train_dataset, batch_size=32, shuffle=True, num_workers=4, pin_memory=True)
val_loader = DataLoader(val_dataset, batch_size=32, shuffle=False, num_workers=2, pin_memory=True)

# Class info
num_classes = len(dataset.classes)
print(f"Found {num_classes} game categories.")
# print(f"{dataset.classes}")


# Device setup
device = torch.device("cuda" if torch.cuda.is_available() else "cpu")
print(f"Using device: {device}")

# Load ResNet18
model = models.resnet18(weights='IMAGENET1K_V1')

# Freeze shallow layers
for param in model.layer1.parameters():
    param.requires_grad = False
for name, param in model.layer2.named_parameters():
    if "0" in name:  # Freeze first block of layer2
        param.requires_grad = False
    else:
        param.requires_grad = True

# Fine-tune deeper layers
for param in model.layer3.parameters():
    param.requires_grad = True
for param in model.layer4.parameters():
    param.requires_grad = True

# Modify final FC layer
model.fc = nn.Sequential(
    nn.Dropout(p=0.5),
    nn.Linear(model.fc.in_features, num_classes)
)

# Move model to device
model.to(device)
model_path = "C:/Users/adm/Downloads/resnet_game_model.pth"
if os.path.exists(model_path):
    model.load_state_dict(torch.load(model_path, map_location=device))
    print(f"Loaded pre-trained model from {model_path}")
else:
    print(f"No pre-trained model found at {model_path}, training from scratch.")

# Loss, optimizer, scheduler
criterion = nn.CrossEntropyLoss(label_smoothing=0.1)
optimizer = optim.AdamW(model.parameters(), lr=0.001, weight_decay=0.001)

# scheduler_plateau = optim.lr_scheduler.ReduceLROnPlateau(optimizer, mode='min', factor=0.5, patience=4)


# Intermediate embeddings collection
intermediate_embeddings = []

def hook(module, input, output):
    # Output shape: (batch_size, 512, 1, 1) -> flatten to (batch_size, 512)
    embedding = output.view(output.size(0), -1)
    intermediate_embeddings.append(embedding.detach().cpu())

# Register hook to avgpool
model.avgpool.register_forward_hook(hook)

def train_model(model, train_loader, val_loader, epochs=15, patience=8):
    train_losses, train_accuracies, val_accuracies = [], [], []
    train_confidences, all_train_preds, all_train_labels, all_train_confs = [], [], [], []

    best_val_acc = 0.0
    epochs_without_improvement = 0

    # scheduler = optim.lr_scheduler.CosineAnnealingLR(optimizer, T_max=epochs, eta_min=1e-6)

    # warmup_scheduler = LinearLR(optimizer, start_factor=0.1, total_iters=5)  # 5 epochs warmup
    # cosine_scheduler = CosineAnnealingLR(optimizer, T_max=epochs - 5)

    scheduler_plateau = optim.lr_scheduler.ReduceLROnPlateau(optimizer, mode='min', factor=0.5, patience=4)
    scheduler_cosine = optim.lr_scheduler.CosineAnnealingLR(optimizer, T_max=epochs - 5, eta_min=1e-6)

    use_cosine = False
    # scheduler = SequentialLR(optimizer, schedulers=[warmup_scheduler, cosine_scheduler], milestones=[5])

    for epoch in range(epochs):
        if epoch == 3:
            for param in model.layer1.parameters():
                param.requires_grad = True
            for param in model.layer2.parameters():
                param.requires_grad = True
            print(f"Unfroze all layers at epoch: {epoch}")
            use_cosine = True

        model.train()
        running_loss, correct, total, train_conf_total = 0.0, 0, 0, 0.0
        start_time = time.time()

        for images, labels in train_loader:
            images, labels = images.to(device), labels.to(device)

            optimizer.zero_grad()
            outputs = model(images)
            softmax_outputs = torch.softmax(outputs, dim=1)
            max_confidences, predicted = torch.max(softmax_outputs, dim=1)
            # Accumulate average confidence



            loss = criterion(outputs, labels)
            loss.backward()
            optimizer.step()

            running_loss += loss.item()
            # _, predicted = outputs.max(1)
            correct += (predicted == labels).sum().item()
            total += labels.size(0)

            train_conf_epoch = max_confidences.sum().item()
            train_conf_total += train_conf_epoch

            all_train_preds.extend(predicted.cpu().tolist())
            all_train_labels.extend(labels.cpu().tolist())
            all_train_confs.extend(max_confidences.cpu().tolist())

        train_acc = correct / total
        train_losses.append(running_loss / len(train_loader))
        train_accuracies.append(train_acc)

        avg_confidence = train_conf_total / total
        train_confidences.append(avg_confidence)


        intermediate_embeddings.clear()

        # Validation
        model.eval()
        val_acc = evaluate_model(model, val_loader)
        val_accuracies.append(val_acc)

        val_loss = 0.0
        with torch.no_grad():
            for images, labels in val_loader:
                images, labels = images.to(device), labels.to(device)
                outputs = model(images)
                loss = criterion(outputs, labels)
                val_loss += loss.item()

        val_loss /= len(val_loader)
        if use_cosine:
            scheduler_cosine.step()
        else:
            scheduler_plateau.step(val_loss)

        epoch_duration = time.time() - start_time
        remaining_epochs = epochs - (epoch + 1)
        est_remaining_time = str(timedelta(seconds=int(epoch_duration * remaining_epochs)))

        print(f"Epoch {epoch + 1}/{epochs} - Loss: {running_loss / len(train_loader):.4f} - "
              f"Train Acc: {train_acc:.4f} - Val Acc: {val_acc:.4f} - "
              f"Time: {epoch_duration:.2f}s - ETA: {est_remaining_time} - "
              f"LR: {optimizer.param_groups[0]['lr']:.2e}")


        # Early stopping check
        if val_acc > best_val_acc:
            best_val_acc = val_acc
            epochs_without_improvement = 0
            print(f"epochs without improvement: {epochs_without_improvement}")
        else:
            epochs_without_improvement += 1
            print(f"epochs without improvement: {epochs_without_improvement}")

        if epochs_without_improvement >= patience:
            print(f"Early stopping triggered after {epoch + 1} epochs.")
            break

    return train_losses, train_accuracies, val_accuracies, train_confidences


def evaluate_model(model, data_loader):
    correct, total = 0, 0

    with torch.no_grad():
        for images, labels in data_loader:
            images, labels = images.to(device), labels.to(device)
            outputs = model(images)
            _, predicted = outputs.max(1)
            correct += (predicted == labels).sum().item()
            total += labels.size(0)

    return correct / total


def plot_training_progress(losses, train_accuracies, val_accuracies, train_confidences):
    plt.figure(figsize=(12, 5))

    plt.subplot(1, 3, 1)
    plt.plot(losses, label="Train Loss", marker="o")
    plt.xlabel("Epoch")
    plt.ylabel("Loss")
    plt.title("Training Loss Over Epochs")
    plt.legend()

    plt.subplot(1, 3, 2)
    plt.plot(train_accuracies, label="Train Accuracy", marker="o", color="green")
    plt.plot(val_accuracies, label="Val Accuracy", marker="o", color="red")
    plt.xlabel("Epoch")
    plt.ylabel("Accuracy")
    plt.title("Training & Validation Accuracy")
    plt.legend()

    plt.subplot(1, 3, 3)
    plt.plot(train_confidences, label="Avg Confidence", marker="o", color="purple")
    plt.xlabel("Epoch")
    plt.ylabel("Confidence")
    plt.title("Avg Train Confidence per Epoch")
    plt.legend()

    plt.tight_layout()
    plt.savefig("C:/Users/adm/Desktop/training_chart.png")
    plt.show()
    plt.close()



if __name__ == "__main__":
    print("Starting training...")
    train_losses, train_accuracies, val_accuracies, train_confidences = train_model(model, train_loader, val_loader)
    print("Training completed!")

    # Save model
    torch.save(model.state_dict(), "C:/Users/adm/Downloads/resnet_game_model.pth")
    print("PyTorch model saved!")



    # Save intermediate embeddings
    embeddings_tensor = torch.cat(intermediate_embeddings, dim=0)
    np.save("C:/Users/adm/source/repos/Website/Website.PL/wwwroot/intermediate_embeddings.npy", embeddings_tensor.numpy())

    # Save file paths corresponding to embeddings
    image_paths = [sample[0] for sample in dataset.imgs]  # Paths stored in ImageFolder
    np.save("C:/Users/adm/Desktop/embedding_to_image.npy", np.array(image_paths))

    # Save file paths corresponding to embeddings
    embedding_paths_file = "C:/Users/adm/source/repos/Website/Website.PL/wwwroot/embedding_paths.txt"

    # Get the image paths from the dataset (train and val split)
    # Because random_split shuffles, we need the indices
    train_indices = train_dataset.indices
    val_indices = val_dataset.indices

    # Combine train and val indices (same order as embeddings_tensor)
    all_indices = train_indices + val_indices

    # Get the corresponding file paths
    all_image_paths = [dataset.samples[i][0] for i in all_indices]

    # Save to text file
    with open(embedding_paths_file, "w", encoding="utf-8") as f:
        for path in all_image_paths:
            f.write(path + "\n")

    print(f"Saved {len(all_image_paths)} embedding paths to {embedding_paths_file}!")

    print("Intermediate embeddings saved!")

    # Visuals
    plot_training_progress(train_losses, train_accuracies, val_accuracies, train_confidences)
    # print("Generating confusion matrix...")
    # plot_confusion_matrix(model, val_loader, dataset.classes)


