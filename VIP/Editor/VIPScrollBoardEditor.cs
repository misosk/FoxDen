using UdonSharpEditor;
using UnityEditor;

[CustomEditor(typeof(VIPScrollBoard))]
public class VIPScrollBoardEditor : Editor
{
    public override void OnInspectorGUI()
    {
        if (UdonSharpGUI.DrawDefaultUdonSharpBehaviourHeader(target)) return;

        EditorGUI.BeginChangeCheck();
        DrawDefaultInspector();
        if (!EditorGUI.EndChangeCheck()) return;

        var board = (VIPScrollBoard)target;
        if (board.viewport == null || board.textA == null || board.textB == null || board.textARect == null || board.textBRect == null) return;

        Undo.RecordObjects(new UnityEngine.Object[] { board.textA, board.textB, board.textARect, board.textBRect }, "Rebuild VIP board");
        board.Rebuild();
        PrefabUtility.RecordPrefabInstancePropertyModifications(board.textA);
        PrefabUtility.RecordPrefabInstancePropertyModifications(board.textB);
        PrefabUtility.RecordPrefabInstancePropertyModifications(board.textARect);
        PrefabUtility.RecordPrefabInstancePropertyModifications(board.textBRect);
    }
}
