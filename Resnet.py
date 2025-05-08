import torch
import torchvision.transforms as transforms
import torchvision.models as models
import torch.nn as nn
from torchvision.datasets import ImageFolder
from torch.utils.data import DataLoader, random_split
from PIL import Image
import os

# Dataset location
image_dir = r"G:\\My Drive\\IGDBdataset"

# Transformation
transform = transforms.Compose([
    transforms.Resize((224, 224)),
    transforms.Grayscale(num_output_channels=3),
    transforms.ToTensor(),
    transforms.Normalize(mean=[0.485, 0.456, 0.406],
                         std=[0.229, 0.224, 0.225])
])

# Load dataset (optional if you want to test)
dataset = ImageFolder(root=image_dir, transform=transform, loader=lambda path: Image.open(path).convert("RGB"))

# Device
device = torch.device("cuda" if torch.cuda.is_available() else "cpu")




# Wrapper class (must match what was saved)
class ResNetWithEmbedding(nn.Module):
    def __init__(self, fine_tuned_model, num_classes):
        super(ResNetWithEmbedding, self).__init__()
        self.features = nn.Sequential(
            fine_tuned_model.conv1,
            fine_tuned_model.bn1,
            fine_tuned_model.relu,
            fine_tuned_model.maxpool,
            fine_tuned_model.layer1,
            fine_tuned_model.layer2,
            fine_tuned_model.layer3,
            fine_tuned_model.layer4,
            fine_tuned_model.avgpool
        )

        self.fc = nn.Linear(fine_tuned_model.fc.in_features, num_classes)
        # self.fc = nn.Sequential(
        #     nn.Dropout(p=0.5),
        #     nn.Linear(fine_tuned_model.fc.in_features, num_classes)
        # )



    def forward(self, x):
        embedding = self.features(x)
        embedding = torch.flatten(embedding, 1)
        # x = self.dropout(embedding)
        logits = self.fc(embedding)
        return logits, embedding



fine_tuned_model = models.resnet18(weights=None)

fine_tuned_model.fc = nn.Linear(fine_tuned_model.fc.in_features, 815)


state_dict = torch.load("C:/Users/adm/Downloads/resnet_game_model.pth", map_location=device)
# Modify the keys in the state dict to match the model's expected keys
new_state_dict = {}
for key, value in state_dict.items():
    if key.startswith('fc.'):
        new_key = key.replace('fc.1', 'fc')  # Change 'fc.' to 'fc.0.' for the sequential layer
        new_state_dict[new_key] = value
    else:
        new_state_dict[key] = value
#
# print(len(dataset.classes))
# Load the modified state dict
fine_tuned_model.load_state_dict(new_state_dict)


# Number of classes (must match your training)
num_classes = 815

# Instantiate and load weights
model = ResNetWithEmbedding(fine_tuned_model, num_classes=815).to(device)
model.eval()

print("✅ Loaded fine-tuned model.")


dummy_input = torch.randn(1, 3, 224, 224).to(device)
torch.onnx.export(
    model,
    dummy_input,
    "C:/Users/adm/source/repos/Website/Website.PL/wwwroot/models/resnet.onnx",
    input_names=["input"],
    output_names=["logits", "embedding"],
    export_params=True,
    opset_version=17,
    do_constant_folding=True,
    dynamic_axes={"input": {0: "batch"}, "logits": {0: "batch"}, "embedding": {0: "batch"}}
)
print("📦 Exported ONNX model with dual outputs (logits, embedding).")
