using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject[] levels;
    private int currentlevelCount = 0;

    private List<CarMove> activeCars = new List<CarMove>();
    private int parkedCars = 0;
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
            ShowLevel(currentlevelCount);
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

        parkedCars = 0;
        activeCars.Clear();
        activeCars.AddRange(levels[index].GetComponentsInChildren<CarMove>());
        Debug.Log("Cars in this level: " + activeCars.Count);
    }
    public void CarParked(CarMove car)
    {
        parkedCars++;
        Debug.Log("Parked cars: " + parkedCars + "/" + activeCars.Count);

        if (parkedCars >= activeCars.Count)
        {
            Debug.Log("All cars parked! Loading next level...");
            ShowNextLevel();
        }
    }
}
