using UnityEngine;
using UnityEngine.SceneManagement;

namespace Resources.Scripts.Scene
{
    public class ChangeScene : MonoBehaviour
    {
        
        public void SceneChanger(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
        
        public void DoExitGame()
        {
            Application.Quit();
        }
    }
}
