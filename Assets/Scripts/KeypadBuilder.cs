using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Genera la cuadrícula del keypad en el editor:
//   1 2 3
//   4 5 6
//   7 8 9
//   C 0 <
// Uso: clic derecho en el componente (o en los tres puntos) -> "Generar keypad".
// La cara frontal mira hacia -Z local: rota este objeto para que mire al jugador.
[RequireComponent(typeof(Keypad))]
public class KeypadBuilder : MonoBehaviour
{
    [SerializeField] float buttonSize = 0.06f;
    [SerializeField] float buttonDepth = 0.02f;
    [SerializeField] float spacing = 0.015f;
    [SerializeField] float labelSize = 0.3f;
    [SerializeField] Material buttonMaterial;
    [SerializeField] Material backplateMaterial;
    [SerializeField] Color labelColor = Color.black;

#if UNITY_EDITOR
    const string RootName = "KeypadGenerado";

    static readonly string[] Labels = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "C", "0", "<" };

    [ContextMenu("Generar keypad")]
    void Build()
    {
        Keypad keypad = GetComponent<Keypad>();
        Clear();

        GameObject root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Generar keypad");
        root.transform.SetParent(transform, false);

        float step = buttonSize + spacing;
        float width = 3 * buttonSize + 4 * spacing;
        float displayHeight = buttonSize;
        float height = 4 * buttonSize + displayHeight + 6 * spacing;

        // Placa trasera
        GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plate.name = "Placa";
        plate.transform.SetParent(root.transform, false);
        plate.transform.localScale = new Vector3(width, height, buttonDepth * 0.5f);
        plate.transform.localPosition = new Vector3(0, 0, buttonDepth * 0.25f);
        if (backplateMaterial) plate.GetComponent<Renderer>().sharedMaterial = backplateMaterial;

        float top = height / 2f;

        // Pantalla
        TextMeshPro display = CreateLabel(root.transform, "Pantalla", "",
            new Vector3(0, top - spacing - displayHeight / 2f, -buttonDepth * 0.1f - 0.001f),
            new Vector2(width - 2 * spacing, displayHeight), labelSize * 1.2f, Color.white);

        GameObject screenBg = GameObject.CreatePrimitive(PrimitiveType.Quad);
        screenBg.name = "FondoPantalla";
        Object.DestroyImmediate(screenBg.GetComponent<Collider>());
        screenBg.transform.SetParent(root.transform, false);
        screenBg.transform.localPosition = new Vector3(0, top - spacing - displayHeight / 2f, -buttonDepth * 0.05f);
        screenBg.transform.localScale = new Vector3(width - 2 * spacing, displayHeight, 1);
        var bgMat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color"));
        bgMat.color = new Color(0.05f, 0.08f, 0.05f);
        screenBg.GetComponent<Renderer>().sharedMaterial = bgMat;

        // Botones
        float gridTop = top - 2 * spacing - displayHeight;
        for (int i = 0; i < Labels.Length; i++)
        {
            int row = i / 3, col = i % 3;
            Vector3 pos = new Vector3((col - 1) * step, gridTop - buttonSize / 2f - row * step, -buttonDepth / 2f);

            // Raíz del botón (sin escala): collider + lógica. Dentro, el cubo visual y el texto.
            GameObject btn = new GameObject("Boton_" + Labels[i]);
            btn.transform.SetParent(root.transform, false);
            btn.transform.localPosition = pos;

            var box = btn.AddComponent<BoxCollider>();
            box.size = new Vector3(buttonSize, buttonSize, buttonDepth);
            box.isTrigger = true;
            var rb = btn.AddComponent<Rigidbody>();   // cinemático: así el trigger detecta colliders sin Rigidbody (dedos, mandos)
            rb.isKinematic = true;
            rb.useGravity = false;

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Visual";
            Object.DestroyImmediate(cube.GetComponent<Collider>());
            cube.transform.SetParent(btn.transform, false);
            cube.transform.localScale = new Vector3(buttonSize, buttonSize, buttonDepth);
            if (buttonMaterial) cube.GetComponent<Renderer>().sharedMaterial = buttonMaterial;

            CreateLabel(btn.transform, "Texto", Labels[i],
                new Vector3(0, 0, -buttonDepth / 2f - 0.001f), new Vector2(buttonSize, buttonSize), labelSize, labelColor);

            var kb = btn.AddComponent<KeypadButton>();
            if (Labels[i] == "C") kb.Setup(keypad, KeypadButton.KeyType.Clear, 0);
            else if (Labels[i] == "<") kb.Setup(keypad, KeypadButton.KeyType.Delete, 0);
            else kb.Setup(keypad, KeypadButton.KeyType.Digit, int.Parse(Labels[i]));
            EditorUtility.SetDirty(kb);
        }

        // Asigna la pantalla al Keypad
        var so = new SerializedObject(keypad);
        so.FindProperty("display").objectReferenceValue = display;
        so.ApplyModifiedProperties();

        EditorUtility.SetDirty(gameObject);
    }

    [ContextMenu("Borrar keypad generado")]
    void Clear()
    {
        Transform old = transform.Find(RootName);
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
    }

    TextMeshPro CreateLabel(Transform parent, string name, string text, Vector3 localPos, Vector2 size, float fontSize, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;

        var tmp = go.AddComponent<TextMeshPro>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.rectTransform.sizeDelta = size;
        return tmp;
    }
#endif
}
