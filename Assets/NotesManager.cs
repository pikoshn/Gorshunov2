using UnityEngine;

public class NotesManager : MonoBehaviour
{
    [Header("UI")]
    public Transform content;
    public GameObject notePrefab;

    public void AddNote()
    {
        Instantiate(notePrefab, content);
    }
}
