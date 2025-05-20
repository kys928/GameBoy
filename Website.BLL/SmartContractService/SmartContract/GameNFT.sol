// SPDX-License-Identifier: MIT
pragma solidity ^0.7.6;

import "@openzeppelin/contracts@3.4.0/token/ERC721/ERC721.sol";
import "@openzeppelin/contracts@3.4.0/access/AccessControl.sol";


contract GameNFT is ERC721, AccessControl {
    uint256 public nextTokenId;

    bytes32 public constant ADMIN_ROLE = keccak256("ADMIN_ROLE");

    struct Game {
        string uri;
        uint256 price;
        bool exists;
    }

    mapping(uint256 => Game) public games;
    mapping(uint256 => string) private _tokenURIs;

    constructor() ERC721("GameNFT", "GNFT") {
        _setupRole(DEFAULT_ADMIN_ROLE, msg.sender);
        _setupRole(ADMIN_ROLE, msg.sender);
    }

    modifier onlyAdmin() {
        require(hasRole(ADMIN_ROLE, msg.sender), "Not an admin");
        _;
    }

    function addGame(
        uint256 gameId,
        string memory _uri,
        uint256 _price
    ) public onlyAdmin {
        require(!games[gameId].exists, "Game already exists");
        games[gameId] = Game(_uri, _price, true);
    }

    function buyGame(uint256 gameId) public payable {
        require(games[gameId].exists, "Game does not exist");
        require(msg.value >= games[gameId].price, "Insufficient payment");

        _mint(msg.sender, nextTokenId);
        _setTokenURI(nextTokenId, games[gameId].uri);
        nextTokenId++;
    }

    function withdraw() public onlyAdmin {
        payable(msg.sender).transfer(address(this).balance);
    }

   
}
