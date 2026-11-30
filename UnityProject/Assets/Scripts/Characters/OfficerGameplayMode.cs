// OfficerGameplayMode.cs — POWER UNKNOWN
// Section 5: Officer Lourduraj & Mehazode Four Connected Gameplay Modes
// Preserves single character identity across all modes without losing progress.

namespace CSVS.GodMode.Characters
{
    public enum OfficerGameplayMode
    {
        NormalOfficer, // Mode A: Walking, running, citizen interaction, investigation, driving
        PoliceArmor,   // Mode B: Blue/black powered armor, enhanced movement, tactical scan
        PoliceVehicle, // Mode C: Transformable police cruiser, pursuit driving, Kevin AI interface
        Mehazode       // Mode D: Giant mechanized combat mode, mechanical scaling, Titan confrontation
    }
}
