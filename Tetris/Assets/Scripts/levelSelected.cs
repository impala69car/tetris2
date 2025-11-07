using UnityEngine;

public class levelSelected : MonoBehaviour
{
    [SerializeField]private PauseMenu pauseMenu;private bool pause = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pause = true;
        notVisiblelevels();
    }
    public void notVisiblelevels()
    {
        if (pauseMenu != null) {
            pause = !pause;
            pauseMenu.gameObject.SetActive(pause);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
