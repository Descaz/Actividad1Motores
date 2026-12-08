using UnrealBuildTool;

public class DeliverServerTarget : TargetRules
{
	public DeliverServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("Deliver");
	}
}
