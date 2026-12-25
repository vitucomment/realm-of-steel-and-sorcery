// PROTOTYPE - NOT FOR PRODUCTION
using System; using System.IO; using System.Linq; using System.Text; using System.Reflection;
using UnityEditor; using UnityEngine; using UnityEngine.UIElements;
namespace Spike.Adr013.EditorTools {
public static class Adr013Dump {
  static string Sig(MethodBase m) => (m.IsStatic?"static ":"")+(m is MethodInfo mi?mi.ReturnType.Name+" ":"")+m.Name+"("+string.Join(", ",m.GetParameters().Select(p=>p.ParameterType.Name+" "+p.Name))+")";
  public static void Run() {
    var sb = new StringBuilder();
    var asms = AppDomain.CurrentDomain.GetAssemblies().Where(a=>a.GetName().Name.Contains("Localization")).ToList();
    sb.AppendLine("ASM: "+string.Join(",",asms.Select(a=>a.GetName().Name)));
    string[] types = {"Unity.Localization.LocalizationSettings","Unity.Localization.Locale","Unity.Localization.LocaleIdentifier","Unity.Localization.Editor.LocalizationEditorSettings","Unity.Localization.Editor.ResourceTableCollection","Unity.Localization.ResourceTable","Unity.Localization.ResourceDatabase","Unity.Localization.TableReference","Unity.Localization.TableEntryReference","Unity.Localization.LocalizedString","Unity.Localization.Providers.ReferencedAssetProvider","Unity.Localization.Editor.ResourceTableCollectionExtensions"};
    foreach (var tn in types) {
      var t = asms.Select(a=>a.GetType(tn)).FirstOrDefault(x=>x!=null);
      if (t==null) { sb.AppendLine("NOTYPE "+tn); continue; }
      sb.AppendLine("== "+tn+" : "+t.BaseType?.Name);
      foreach (var m in t.GetMembers(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly)) {
        if (m is MethodBase mb) { if (mb.IsSpecialName && !(mb is ConstructorInfo)) continue; sb.AppendLine("  M "+(mb.IsPublic?"pub ":"priv ")+Sig(mb)); }
        else if (m is PropertyInfo pi) sb.AppendLine("  P "+pi.PropertyType.Name+" "+pi.Name);
        else if (m is FieldInfo fi) sb.AppendLine("  F "+(fi.IsPublic?"pub ":"priv ")+fi.FieldType.Name+" "+fi.Name);
      }
    }
    var ps = ScriptableObject.CreateInstance<PanelSettings>(); var so = new SerializedObject(ps); var it = so.GetIterator(); sb.AppendLine("== PanelSettings props");
    while (it.NextVisible(true)) sb.AppendLine("  "+it.propertyPath+" "+it.propertyType);
    foreach (var p in typeof(PanelSettings).GetProperties()) sb.AppendLine("  PP "+p.PropertyType.Name+" "+p.Name);
    File.WriteAllText("../../production/qa/evidence/spike-adr013-2026-12-25/api-dump.txt", sb.ToString());
    EditorApplication.Exit(0);
  }
}}
