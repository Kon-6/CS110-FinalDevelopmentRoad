# Clocked Out — CS110 Final Development Road

Kevin Contreras · Solo Unity project

[Play in your browser](https://kon-6.itch.io/clocked-out) · [Product page](https://kon-6.github.io/CS110-FinalDevelopmentRoad/)

Explore a restaurant after closing, read notes, collect keys and escape the monster.

Browser Instructions: If a mouse-lock warning appears in Safari, close the message and click inside the game to enable mouse controls.

## Run the game

On a desktop browser, select **Run game**, click inside the game and choose **Play**. Use WASD to move, the mouse to look, E to interact, F to toggle the flashlight after picking it up, Esc to pause and R to restart after death.

To run from source, clone this repository and add the [ClockedOut](ClockedOut/) folder in Unity Hub. Use Unity 6000.6.8f1. Let the packages load, open [MainMenu.unity](ClockedOut/Assets/Scenes/MainMenu.unity) and press Play. Start the game from the menu to enter the Restaurant scene.

## My work and evidence

I built the restaurant escape game and connected the player controls, interactions, lighting and chase sequence. I used AI assistance for debugging, tests, website development and documentation.

- **Gameplay and modules** — [PlayerMovement](ClockedOut/Assets/PlayerMovement.cs) handles movement, [MouseLook](ClockedOut/Assets/MouseLook.cs) controls the view and [PlayerInteract](ClockedOut/Assets/PlayerInteract.cs) checks what the player can reach. To check progression, interact with a note, collect the key and reach the exit.
- **Input and error handling** — [FlashLightToggle](ClockedOut/Assets/FlashLightToggle.cs) checks for a Light component during initialization. If it is missing, the script warns and disables itself. With a valid light, collecting the flashlight enables it. The F key toggles it after pickup.
- **Regression tests** — In Unity, open Window → General → Test Runner → EditMode → Run All. The [flashlight tests](ClockedOut/Assets/ClockedOutTests/FlashlightTests.cs) cover pickup, repeated pickup and a missing Light. The missing-component test initially failed. All three passed after the [fix](https://github.com/Kon-6/CS110-FinalDevelopmentRoad/commit/a529d2563e1324c07a87defaed814e4609dc5ca1).
- **Maintenance** — To change interaction distance, edit the raycast range in PlayerInteract.cs. Test the same object just inside and outside the new range, then rerun the flashlight tests.
- **Website and release** — [index.html](index.html) contains the product page. Follow its play link to itch.io and verify the game reaches the main menu and starts gameplay.

## Repeat the Web build

1. Install Web Build Support for this Unity version. In File → Build Profiles, select Web. Check that MainMenu is first and Restaurant is second in the enabled scenes.
2. Run the EditMode tests. Build and Run into a new versioned folder, such as ClockedOutWeb_v0.1.1. Check the menu, movement, flashlight and interactions in the browser.
3. Zip the folder contents with index.html at the ZIP root alongside Build and TemplateData. Use the matching version in the archive name, such as ClockedOutWeb_v0.1.1.zip.
4. Set the ZIP as the browser build on itch.io. Test the public page in a signed-out window. If a release fails, restore the previous working archive, ClockedOutWeb_v0.1.0.zip, and repeat the browser checks.

## 🎬 Official Game Trailer

[Watch the Clocked Out Trailer](https://kon-6.github.io/CS110-FinalDevelopmentRoad/Clocked_Out_Trailer.mp4)
