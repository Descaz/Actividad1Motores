using UnrealBuildTool;

public class DeliverClientTarget : TargetRules
{
	public DeliverClientTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Client;
		ExtraModuleNames.Add("Deliver");
	}
}
