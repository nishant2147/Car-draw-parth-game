using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject[] levels;
    private int currentlevelCount = 0;

    void Start()
    {
        ShowLevel(0);
    }

    void Update()
    {
        
    }
    public void ShowNextLevel()
    {
        if (currentlevelCount < levels.Length - 1)
        {
            levels[currentlevelCount].SetActive(false);
            currentlevelCount++;
            levels[currentlevelCount].SetActive(true);
        }
        else
        {
            Debug.Log("All levels completed!");
        }
    }

    private void ShowLevel(int index)
    {
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].SetActive(i == index);
        }
    }
}
