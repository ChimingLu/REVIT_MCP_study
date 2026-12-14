using System;
using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;

#if !REVIT2022_OR_GREATER
namespace RevitMCP.Core
{
    // Revit 2020/2021 相容替身：上游新增的 RFA 族群編輯與避難步行距離工具依賴
    // GroupTypeId / SpecTypeId / Definition.GetDataType 等 2022+ API，舊版改回報「不支援」，
    // 讓其餘工具仍可在 2020/2021 正常建置與執行。
    internal static class LegacyApiGuard
    {
        public static NotSupportedException Unsupported(string tool) =>
            new NotSupportedException($"{tool} 需要 Revit 2022 以上版本（此版本 API 缺少必要成員）");
    }

    public partial class CommandExecutor
    {
        private object RfaGetDocumentInfo(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_get_document_info");
        private object RfaCreateReferencePlane(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_create_reference_plane");
        private object RfaCreateExtrusion(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_create_extrusion");
        private object RfaAddParameter(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_add_parameter");
        private object RfaSetFamilyType(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_set_family_type");
        private object RfaCreateDimension(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_create_dimension");
        private object RfaAlignToReferencePlane(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_align_to_reference_plane");
        private object RfaCreateSweep(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_create_sweep");
        private object RfaCreateBlend(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_create_blend");
        private object RfaCreateReferenceLine(JObject parameters) => throw LegacyApiGuard.Unsupported("rfa_create_reference_line");
    }

    public class EgressAuditService
    {
        public static object ExecuteEgressAudit(Document doc, JObject parameters) => throw LegacyApiGuard.Unsupported("egress audit");
    }

    public class EgressSheetNoteService
    {
        public static object GenerateEgressSheetNote(Document doc, JObject parameters) => throw LegacyApiGuard.Unsupported("egress sheet note");
    }
}
#endif
