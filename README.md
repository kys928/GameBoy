# GameBoy

GameBoy is an academic game-store prototype exploring how conventional web applications can integrate blockchain-based game ownership. It combines a layered C#/.NET application, a relational data layer and an Ethereum-compatible smart contract.

## What the project demonstrates

- A game catalog, user accounts, purchases and game ownership workflows.
- A Solidity ERC-721 contract using OpenZeppelin, with administrative game registration, purchase-triggered token minting and withdrawal functions.
- C# services for interacting with the smart contract, including contract deployment and typed function calls.
- A separate AI-assisted game search component in the application.

## Architecture

| Layer | Responsibility |
| --- | --- |
| [Website.PL](Website.PL/) | ASP.NET Core presentation layer and Razor Pages |
| [Website.BLL](Website.BLL/) | Business logic, authentication, game services and blockchain integration |
| [Website.DAL](Website.DAL/) | Entity Framework Core data access, repositories and migrations |
| [GameNFT.sol](Website.BLL/Services/SmartContract/SmartContract/GameNFT.sol) | ERC-721 ownership contract |

## Technology

C#, .NET 8, ASP.NET Core, Razor Pages, Entity Framework Core, MySQL, Solidity and OpenZeppelin.

## Exploring the code

Open [Website.sln](Website.sln) with a .NET 8-compatible development environment. The original [blockchain operation plan](Blockchain_Operation_Plan.md) documents the intended testnet integration and research decisions.

The application requires appropriate local database, authentication and blockchain configuration. Do not commit credentials or wallet private keys. The historical plan references Polygon Mumbai; this is not a current deployment guide.

## Project scope

This is an educational prototype, not an audited smart contract, production marketplace or live financial service. The repository illustrates the architecture and implementation; current deployment and end-to-end operation have not been independently revalidated.
