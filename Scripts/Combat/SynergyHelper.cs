using Godot;

namespace TheNewSurvivalGame;

/// <summary>
/// Central entry for synergy VFX + escalation. Call from modifiers / shape effects.
/// </summary>
public static class SynergyHelper
{
    public static void Trigger(Node treeOwner, string label, float baseIntensity = 1f)
    {
        if (treeOwner == null) return;
        var tree = treeOwner.GetTree();
        if (tree == null) return;

        float escalation = SynergyEscalation.RegisterSynergy();
        float intensity = baseIntensity * escalation;

        var combat = tree.Root.GetNodeOrNull<CombatEvents>("/root/CombatEvents");
        combat?.EmitSynergy(label, intensity);
    }
}
