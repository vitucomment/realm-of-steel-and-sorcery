// PROTOTYPE - NOT FOR PRODUCTION
using System; using System.IO; using System.Linq; using System.Text; using System.Collections.Generic;
using UnityEditor; using UnityEngine; using Unity.Localization; using Unity.Localization.Editor;
namespace Spike.Adr013.EditorTools {
public static class Adr013Loc {
  public const string Dir = "Assets/Spike/Adr013/Loc/";
  static StringBuilder Sb = new StringBuilder();
  static void Dump(UnityEngine.Object o, string tag) { var so = new SerializedObject(o); var it = so.GetIterator(); Sb.AppendLine("== "+tag);
    while (it.NextVisible(true)) { string v = it.propertyType==SerializedPropertyType.String?it.stringValue:it.propertyType==SerializedPropertyType.Integer?it.intValue.ToString():it.propertyType==SerializedPropertyType.ObjectReference?(it.objectReferenceValue?it.objectReferenceValue.name:"null"):""; Sb.AppendLine("  "+it.propertyPath+" "+it.propertyType+" "+v); } }
  public static void Run() {
    int code = 0;
    try { Build(); } catch (Exception e) { Debug.LogException(e); Sb.AppendLine("EXC "+e); code = 1; }
    File.WriteAllText("../../production/qa/evidence/spike-adr013-2026-12-25/loc-setup-dump.txt", Sb.ToString());
    EditorApplication.Exit(code);
  }
  public static void Build() {
    if (AssetDatabase.IsValidFolder(Dir.TrimEnd('/'))) AssetDatabase.DeleteAsset(Dir.TrimEnd('/'));
    Directory.CreateDirectory(Dir); AssetDatabase.Refresh();
    var s = ScriptableObject.CreateInstance<LocalizationSettings>(); AssetDatabase.CreateAsset(s, Dir+"LocalizationSettings.asset");
    var pt = new Locale("pt-BR","Português (Brasil)"); var en = new Locale("en","English");
    s.AddLocale(pt); s.AddLocale(en);
    Dump(s, "settings(com locales)");
    { var so = new SerializedObject(s); var l = so.FindProperty("m_AvailableLocales"); for (int i=0;i<l.arraySize;i++){ var e=l.GetArrayElementAtIndex(i); var cp=e.FindPropertyRelative("m_Code"); var fb=e.FindPropertyRelative("m_FallbackCode"); Sb.AppendLine("loc["+i+"] code="+(cp!=null?cp.stringValue:"?")+" fbprop="+(fb!=null)); if(fb!=null && cp!=null && cp.stringValue=="en") fb.stringValue="pt-BR"; } so.ApplyModifiedPropertiesWithoutUndo(); }
    var sso = new SerializedObject(s);
    Sb.AppendLine("avail="+s.AvailableLocales.Count+" projectLocale="+(s.ProjectLocale?.Code??"null"));
    EditorUtility.SetDirty(s); AssetDatabase.SaveAssets();
    LocalizationEditorSettings.ActiveSettings = s;
    { var so2 = new SerializedObject(s); var prov = new Unity.Localization.Providers.ReferencedAssetProvider(); var arr = so2.FindProperty("m_ResourceDatabase.m_AssetProvider.m_Providers"); arr.arraySize = 1; arr.GetArrayElementAtIndex(0).managedReferenceValue = prov; so2.FindProperty("m_ResourceDatabase.m_AssetProvider.m_Selected").managedReferenceValue = prov; so2.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(s); AssetDatabase.SaveAssets(); }
    Dump(s, "settings(antes)");
    foreach (var n in new[]{"Conteudo","UI","Sistema","Controle"}) {
      var c = LocalizationEditorSettings.CreateCollection(Dir.TrimEnd((char)47), n);
      if (c==null) { Sb.AppendLine(n+" COLECAO NULA"); continue; }
      Sb.AppendLine(n+" provider='"+c.ProviderId+"' tables="+c.Tables.Count+" path="+AssetDatabase.GetAssetPath(c));
      if (c.Tables.Count==0) { LocalizationEditorSettings.AddTable(c, pt); LocalizationEditorSettings.AddTable(c, en); }
      LocalizationEditorSettings.CreateStringEntry(c, "k_comum");
      LocalizationEditorSettings.CreateStringEntry(c, "k_so_ptbr");
      foreach (var t in c.Tables) { t.AddStringEntry("k_comum", t.LocaleIdentifier.Code=="pt-BR" ? "Texto pt "+n : "Text en "+n, null); if (t.LocaleIdentifier.Code=="pt-BR") t.AddStringEntry("k_so_ptbr","Só em pt "+n,null); EditorUtility.SetDirty(t); }
      EditorUtility.SetDirty(c);
      if (n=="Conteudo") Dump(c, "collection Conteudo");
    }
    AssetDatabase.SaveAssets();
    { var so3 = new SerializedObject(s); var pl = so3.FindProperty("m_PreloadTables"); var marked = new[]{"Conteudo","UI","Sistema"}; pl.arraySize = marked.Length;
      for (int i = 0; i < marked.Length; i++) pl.GetArrayElementAtIndex(i).FindPropertyRelative("m_TableCollectionName").stringValue = marked[i];
      so3.FindProperty("m_PreloadBehavior").intValue = (int)PreloadBehavior.PreloadSelectedLocaleAndFallbacks;
      so3.FindProperty("m_ProjectLocaleCode").stringValue = "pt-BR";
      so3.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(s); AssetDatabase.SaveAssets();
      Sb.AppendLine("preloadBehavior="+LocalizationSettings.PreloadBehavior+" projectLocale="+s.ProjectLocale?.Code); }
    Dump(s, "settings(depois)");
    Sb.AppendLine("providers: sel="+(s.SelectedProvider?.GetType().FullName??"null")+" providerTypes="+string.Join(",",AppDomain.CurrentDomain.GetAssemblies().SelectMany(a=>{try{return a.GetTypes();}catch{return new Type[0];}}).Where(t=>typeof(Unity.Localization.Providers.IAssetProvider).IsAssignableFrom(t)&&!t.IsAbstract).Select(t=>t.FullName)));
  }
}}
