# CHARACTER PREFAB RUNTIME VERIFICATION
**Builder:** `CharacterAnimatorBuilder.BuildAllCharacterAnimatorsAndPrefabs()` (`Assets/Editor/CharacterModelImporter.cs`)  

- **Configured Prefabs:** `PF_OfficerLourduraj` (`AC_OfficerLourduraj`), `PF_PoliceArmor` (`AOC_PoliceArmor`), `PF_StrengthHeroRaj` (`AC_StrengthHeroRaj`), `PF_WaterGirl` (`AC_WaterGirl`).
- **Control Isolation:** `CharacterSwitchManager` ensures only the active character runs `CentralizedPlayerController` while inactive characters enter `CharacterAIController` standby.
- **Runtime Instantiation Status:** **Pending Unity Hub license activation** (Exit Code 198) to run the menu builder and verify live prefab spawning in `Phase04_PlayableTest.unity`.
