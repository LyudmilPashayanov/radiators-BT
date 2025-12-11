# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

[Unreleased]
### Added
- [WT-332] Added painting and stair rails
- [MOW-46] Added floor switching being dynamic and expandable with access to the roof floor
### Update
- [MOW-36] Updated project to use the latest version of the VirtualStudio SDK
### Fixed
- [WT-340] Fixed an issue where laundry room radiator was obstructed by the wall when entering from First Person Mode
- [WT-339] Added a collider to the kitchen cabinet


[0.15.6]
### Fixed
- [WT-313] Fixed temperature label not matching room navigation buttons temperature

[0.15.5]
### Updated
- Updated BlueTea General from version 8.8.3 to version 8.8.4

[0.15.4]
### Changed
- [BTB-904] Changed the layers of the inspectable items to fix an issue that was introduced in Unity 2022 
### Updated
- Updated BlueTea Actions from version 7.2.0 to version 7.2.1
- Updated BlueTea VirtualStudio from version 11.1.1 to version 11.2.2

[0.15.0]
### Added
- [WT-312] Added Boiler_Drain_Tap for draining the boiler
### Fixed
- [WT-312] Fixed an issue where entering overview mode via the inspection mode would not always have the correct camera offset
### Changed
- [WT-312] Renamed incorrect Boiler_Drain_Tap to Boiler_Filling_Tap
### Updated
- Updated BlueTea Actions from version 7.1.0 to version 7.2.0
- Updated BlueTea Input System from version 1.7.0 to version 1.8.0

## [0.14.2]
### Fixed
- [WT-307] Fixed an issue where Overview Mode UI was never enabled again after closing a questionnaire due to a child(`ExitZoomButton(Clone)`) existing in the `AdditionalBehindPauseMenuPanels` game object
- [WT-284] Fixed certain ItemInspectObjects items still going towards walls by settings changing the parent game object layer and changing the children layers recursively

## [0.14.1]
### Fixed
- [WT-296] Disabled ClearDepth on the 3DGuiCam to prevent holograms being visible through walls
- [WT-296] Fixed ClickOnRadiatorPartAction finishing without input from the user because RadiatorPart was null

## [0.14.0]
### Added
- [WT-259] Created an action to set the volume flow of radiators
- [WT-283] Added temperature labels to the rooms while in overview mode
- [WT-283] Created an action to enable/disable the temperature labels in overview mode
### Changed
- [WT-283] Reduced box colliders size of the Children_Toys.prefab
- [WT-292] Raised all radiators a bit higher
- [WT-286] Adjust living room couch radiator camera
- [WT-282] Renamed waterTapKnob to StaticValveKnob
### Fixed 
- [WT-284] Fixed an issue where Item Inspect UI was overlapping with overview mode UI
- [WT-286] Fixed an issue where item inspect had the incorrect layer causing them to go through walls
- [WT-288] Fixed clamp out position on the design radiator
- [WT-266] Fixed an issue where the radiator knobs were blocking clicking on the root of the radiator part
### Updated
- Updated BlueTea VirtualStudio from version 11.1.0 to version 11.1.1
- Updated BlueTea VirtualStudio from version 5.6.0 to version 5.7.1

[0.13.0]
### Added
- [WT-263] Added radiator parts under the scene which the ItemInspectionAction can use
- [WT-263] Added ItemInspectionAction
### Fixed
- [WT-270] Unpausing when a questionnaire is active will not show the overview mode
- [WT-267] Renamed Adult bedroom to master bedroom in the UI

[0.12.0]
### Added
- [WT-253] added ShowTemperatureReadingClampAction to enable clamps on a radiator
### Changed
- [WT-265] Hid the lamp when switching to the first floor to prevent clicking issues
- [WT-265] Adjusted player spawn location further back to have a better view of the hallway
- [WT-253] Adjusted radiators part models to fit nicely on the radiators
- [WT-253] Moved the chairs & table in the dining room to allow for more room for the player to walk
- [WT-253] Changed scaling of kitchen & dining room radiators
- [WT-222] IsHidden set to false for the CheckRoomTemperatureAction properties Temperature & Tolerance
- [WT-222] IsHidden set to false for the SetRoomTemperatureAction property Temperature

[0.11.0]
### Changed
- [WT-193] Disabled 3DGuiCam & 2DGuiCam to save performance since they weren't used
- [WT-193] Changed Graphics API to Vulkan
- [WT-193] Scripting backend changed to IL2CPP to improve performance
- [WT-193] Enabled streamingMipmapsActive & Use incremental GC

## [0.10.0]
### Added
- [WT-238] Added water tap to the boiler and made it a clickable world object
- [WT-238] Expansion Tank is now a clickable world object
- [WT-245] Added HighlightRadiatorPartAction to highlight a specific part on radiator
### Fixed
- [WT-230] OverviewMode UI now disappears when a questionnaire is shown & when dialog is opened
### Changed
- [WT-245] Moved actions related to the heating system to a new folder
- [WT-240] Added Thermostat incorrect and correct placement world objects
- [WT-234] Updated the location trigger for the second floor hallway to not included the staircase
### Fixed
- [WT-238] Fixed an issue where clicking on radiator part would break the volume regulator
### Updated
- Updated BlueTea Locations from version 1.4.5 to version 1.5.0

## [0.9.0]
### Added
- [WT-222] Added CheckRoomTemperatureResponseAction that can be used to check if the player did setup the system correctly
- [WT-222] Added CheckRoomTemperatureAction to check if the rooms match a set temperature
- [WT-221] Added SetRoomTemperatureAction to set the room temperature
- [WT-217] Added dynamic system calculation to the heating system manager
- [WT-220] Added ClickOnRadiatorPartAction to detect if a user clicked on a part of a radiator
- [WT-206] Added buttons for hallway(first & second floor) & one for the dining room 
- [WT-220] Added ClickOnRadiatorPartAction to detect if a user clicked on a part of a radiator
- [WT-206] Added buttons for hallway(first & second floor) & one for the dining room
- [WT-210] Added custom ToggleGameplayInteractionAction to disable new player controller, cinemachine & UIToolkit
- [WT-184] Added volume flow control UI to control radiator volume flow
- [WT-187] Added static system volume flow calculation for room temperatures
- [WT-202] Added new boiler model to house
- [WT-193] Added an automate option to the UIClickAction
- [WT-191] The toggle used for overview mode now displays text based on what the next click will trigger
### Fixed
- [WT-216] Fixed LocationAction not working due to base.Awake not being called
- [WT-225] Fixed camera transition causing a barrel roll when switching to different rooms
- [WT-227] Fixed OverviewMode UI being visible after the lesson finished
- [WT-210] Fixed player not being able to rotate around with the arrow keys while in first person
- [WT-214] Fixed near clip plane being to high
- [WT-209] Fixed an  issue where UIClickAction events would unregister immediately after registering the action when a step had no delay and set to repeat multiple times
- [WT-184] Added volume flow control UI to control radiator volume flow
- [WT-187] Added static system volume flow calculation for room temperatures
- [WT-202] Added new boiler model to house
- [WT-193] Added an automate option to the UIClickAction
- [WT-204] Fixed an issue where certain buttons would not call `OnActionFinished` when using the UIClickAction
- [WT-197] Fixed character clothes not being loaded when playing a build
### Changed
- [WT-206] Changed buttons order in the navigation container to reflect heating system logic
- [WT-207] Reduced the speed of the orbit camera for the overview mode
- [WT-196] Changed the direction of bedrooms doors
- [WT-189] Replaced FPController with a first person character that uses cinemachine
- Updated BlueTea VirtualStudio from version 10.5.0 to version 11.1.0
- Updated BlueTea Actions from version 7.0.0 to version 7.1.0
- Updated BlueTea General from version 8.8.2 to version 8.8.3
- Updated BlueTea Locations from version 1.4.3 to version 1.4.5
### Removed
- [WT-194] Removed hard-coded highlight for `InspectableObjects`

## [0.8.0]
### Added
- [WT-185] Added `SetRadiatorPartOnRadiatorAction` which can be used to spawn a part of a specified Radiator in the house
- [WT-185] Added spawn locations for parts on the radiator
- [WT-185] Added placeholder radiator parts
- [WT-185] Added service settings where developer can setup all radiator parts and create templates for a static & dynamic radiators
- [WT-177] Action to enable/disable interaction with InspectableObjects
- [WT-173] Added new characters based on Character Customizer version 1.1 asset
- [WT-183] Added Dynamic / Static system switch
- [WT-179] Added a button in inspection mode that allows users to exit to the FPS Controller
### Fixed
- [WT-185] Fixed an issue where the player was able to fall off the second floor 
- [WT-177] Fixed being able to click on an InspectableObject when clickable is set to false
- [WT-178] Fixed hiding of Overview mode UI to allow clicking on the pause menu items.
- [WT-178] Fixed null reference exception for Overview Mode UI when restarting a level.
- [WT-176] Fixed error clicking on a room navigation when the floor of that room was disabled
- [WT-169] Fixed bathroom sink having a hole
- [WT-169] Fixed stairs being see-through and added stair ceiling
- [WT-169] Fixed kitchen not being double-sided
### Changed
- Updated BlueTea Actions from version 6.4.3 to version 7.0.0
- Updated BlueTea VirtualStudio from version 10.5.0 to version 11.0.0
- Updated BlueTea WorldLibrary Office from version 2.4.0 to version 2.4.1

## [0.7.0] - 2023-09-06
### Added
- [WT-174] Added UIToggleAction to allow editor to toggle UIToolkit elements
- [WT-170] Added OverviewModeAction to allow editor to enable/disable overview mode
- [WT-141] Added camera system for overview
- [WT-141] Added functionality to enable/disable floors and floor parts
- [WT-141] Added locations/rooms to the house
- [WT-141] Updated the house structure into pieces so the player can hide rooms separately. Also changed the grass texture.
- [WT-158] Added lights to house
- [WT-160] Updated the action list. Not used actions are now removed from the project and enabled some new actions
### Changed
- [WT-139] Updated the project from Unity 2020 LTS to Unity version 2022
- Updated BlueTea Actions from version 5.2.2 to version 6.4.3
- Updated BlueTea AI from version 3.2.0 to version 4.1.0
- Updated BlueTea Character Controller from version 2.1.2 to version 2.7.0
- Updated BlueTea Actions from version 7.0.0 to version 7.0.2
- Updated BlueTea General from version 8.8.2 to version 8.8.3
- Updated BlueTea Locations from version 1.4.3 to version 1.4.4

- Updated BlueTea Development Workflow from version 0.8.0 to version 0.10.1
- Updated BlueTea General from version 8.3.0 to version 8.8.2
- Updated BlueTea HTTP from version 6.5.1 to version 6.6.1
- Updated BlueTea Input System from version 1.5.1 to version 1.7.0
  - **[BTB-807] Added possibility to bind the Skip functionality used for skipping Text to speech. Default is set to backspace.**
- Updated BlueTea Inventory from version 5.4.1 to version 5.5.2
- Updated BlueTea Locations from version 1.2.0 to version 1.4.3
- Updated BlueTea VirtualStudio from version 9.2.9 to version 10.5.0
  - **[BTB-835] Fixed issue with version checker wrongfully specifying versions like 0.5.1 greater than 0.7.0 because of any true value being correct when comparing**
  - **[BTB-835] Added support for auto updating to a new version when a VirtualStudio environment has multiple games available**
- Updated BlueTea Wearables from version 3.2.0 to version 3.3.0
- Updated BlueTea WorldLibrary General from version 2.2.0 to version 2.2.2
- Updated BlueTea WorldLibrary Office from version 2.2.1 to version 2.4.0
### Removed
- [WT-139] Removed ActivateWorldObjectsAction as this will be replaced by ActivateMultipleWorldObjectsAction
- [BTB-804] Removed the Hazard building block

## [0.6.0] - 2022-01-24
### Added
- Initial changelog
