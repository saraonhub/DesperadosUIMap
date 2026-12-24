# Desperados Interactive Map
![Unity](https://img.shields.io/badge/Unity-6-black?logo=unity)
![C%23](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Figma](https://img.shields.io/badge/Figma-F24E1E?logo=figma&logoColor=white)

<img width="1470" height="820" alt="Screenshot 2026-12-24 at 23 31 00" src="https://github.com/user-attachments/assets/5e772416-2d29-4cea-9fae-8e2f49cd34e8" />
<img width="1470" height="817" alt="Screenshot 2026-12-24 at 23 31 54" src="https://github.com/user-attachments/assets/d0aedf53-0919-46ef-8241-ba0daf92e627" />
<img width="1470" height="816" alt="Screenshot 2026-12-24 at 23 31 13" src="https://github.com/user-attachments/assets/3ceb4ba2-4c00-4142-9e42-f7fe9cab4b31" />

[![Demo](https://img.shields.io/badge/%E2%96%B6%20DEMO-SEE%20HERE-C0392B?style=for-the-badge)](https://canva.link/isen6034yyt2xsn)


**A data-driven, interactive Wild West map UI built in Unity.**
Zoom to your cursor, drag to explore, click a town to open its info card, set a waypoint and fast travel.

## 📖 About
 
This project is a UI/UX study of an interactive world map for my Desperados series. The goal was to design and implement a map screen that feels smooth and responsive, and that is easy to extend with new locations without touching code.
 
The card layout was designed in **Figma** first and then rebuilt in Unity with layout groups, so cards adapt to different amounts of content.

## ✨ Features
 
| | Feature | Details |
|---|---|---|
| 🔍 | **Zoom to cursor** | Scroll to zoom toward the mouse position. The point under the cursor stays under the cursor. Zoom is multiplicative (consistent feel) and clamped between 1x and 2.5x. |
| 🖐️ | **Pan with limits** | Drag to move the map. Movement is clamped to the map edges, so the background never shows through. |
| ✨ | **Smooth motion** | Zoom and position follow target values using `SmoothDamp`, so input never feels jerky. |
| 📍 | **10 map markers** | Cities and ranches with their names displayed next to the marker. |
| 🪪 | **Place cards** | Clicking a marker opens a card with the place name, photo, **Services** and **Activities**. Each place has a different number of entries. |
| 🧭 | **Waypoint** | Set or clear with the `A` key or the card button. Only one waypoint at a time, and you can clear it by clicking the icon on the map. |
| 🐎 | **Fast Travel (UI concept)** | `E` key or card button moves the player marker to the selected place. The button is disabled if the player is already there. |
| 🔊 | **Click sound** | One consistent sound for all button interactions. |
 
> Fast travel is intentionally a **UI concept**: it moves the player marker but has no gameplay logic behind it yet. The architecture is ready for a real implementation.
 
---
 
## 🎮 Controls
 
| Action | Input |
|---|---|
| Zoom in / out | Mouse wheel |
| Pan | Hold the pan button and drag |
| Reset view | R |
| Open a place card | Click a marker |
| Set / clear waypoint | `A` or the **Waypoint** button on the card |
| Clear waypoint from the map | Click the waypoint icon on the marker |
| Fast travel | `E` or the **Fast Travel** button on the card |
 
All bindings live in the **Input Actions** asset and can be changed without touching code.
 
---
 
## 🧱 Project structure
 
All scripts live in the `DesperadosMap` namespace.
 
| Script | Responsibility |
|---|---|
| `MapController` | Zoom to cursor, pan, clamping, reset, smooth movement |
| `PlaceData` | `ScriptableObject` holding one place: name, type, image, services, activities |
| `PlaceMarker` | A map marker. Opens the card on click and shows the waypoint and player icons |
| `PlaceCard` | The info card. Fills itself from a `PlaceData`, handles waypoint and fast travel input |
| `PlaceEntryView` | One icon + label entry inside a card |
| `Waypoint` | Static class holding the current waypoint, raises an event when it changes |
| `PlayerLocation` | Static class holding the player's current place, raises an event when it changes |
| `PlayerStart` | Sets the starting location of the player |
 
---
 
## 🙏 Credits
  
- UI Assets: Sara Popović
- Font: IM Fell English SC, Copyright (c) 2010, Igino Marini (mail@iginomarini.com)
- Sound effects: FC User Interface SFX by FCaudio (Unity Asset Store)
 
---
 
## 👩‍💻 Author
 
**_Sara Popović_**
 [LinkedIn](https://www.linkedin.com/in/sara-popovic24) · Email: sarapopovic24@yahoo.com
 
