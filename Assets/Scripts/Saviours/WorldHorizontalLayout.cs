using UnityEngine;

[ExecuteAlways]
public class WorldHorizontalLayout : MonoBehaviour
{
    [SerializeField] public float spacing = 1.5f;
    [SerializeField] public bool centerAlign = true;
    [SerializeField] public bool DestroyOnStart = true;

    private Vector3 realPosition;

    private void Awake()
    {
       // if (DestroyOnStart) Destroy(this.GetComponent<WorldHorizontalLayout>());
        realPosition = transform.localPosition;
    }

    private void Start()
    {
        transform.position = realPosition;
    }
    private void Update()
    {
        ArrangeChildren();
    }

    public void ArrangeChildren()
    {

        int childCount = transform.childCount;
        if (childCount == 0) return;



        float totalWidth = (childCount - 1) * spacing;
        float startX = 0;
        if (centerAlign)
        {
             startX = -totalWidth / 2;
        }
       

        for (int i = 0; i < childCount; i++)
        {
            UnityEngine.Transform child = transform.GetChild(i);
            if (!child.gameObject.activeSelf) continue;

            Vector3 pos = child.localPosition;
            pos.x = startX + (i * spacing);
            child.localPosition = pos;
        }
    }
}