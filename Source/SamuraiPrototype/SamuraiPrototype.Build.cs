// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class SamuraiPrototype : ModuleRules
{
	public SamuraiPrototype(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"SamuraiPrototype",
			"SamuraiPrototype/Variant_Platforming",
			"SamuraiPrototype/Variant_Platforming/Animation",
			"SamuraiPrototype/Variant_Combat",
			"SamuraiPrototype/Variant_Combat/AI",
			"SamuraiPrototype/Variant_Combat/Animation",
			"SamuraiPrototype/Variant_Combat/Gameplay",
			"SamuraiPrototype/Variant_Combat/Interfaces",
			"SamuraiPrototype/Variant_Combat/UI",
			"SamuraiPrototype/Variant_SideScrolling",
			"SamuraiPrototype/Variant_SideScrolling/AI",
			"SamuraiPrototype/Variant_SideScrolling/Gameplay",
			"SamuraiPrototype/Variant_SideScrolling/Interfaces",
			"SamuraiPrototype/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
