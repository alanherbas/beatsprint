namespace Beatsprint.Editor {
public static class Phase08FinalChecks {
 public static void Presentation(){Phase08WindowsBuild.Batch();Phase08FlowPlayChecks.Batch();}
 public static void Batch(){Phase08SaveChecks.Batch();Phase08MediaChecks.Batch();Phase08ContentChecks.Batch();Phase08WindowsBuild.Batch();Phase08FlowPlayChecks.Batch();}
}
}
