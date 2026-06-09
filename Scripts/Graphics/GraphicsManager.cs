using UnityEngine;

public class GraphicsManager : MonoBehaviour
{
    void Start()
    {
        QualitySettings.SetQualityLevel(5);

        Application.targetFrameRate = 120;

        RenderSettings.fog = true;

        DynamicGI.UpdateEnvironment();
    }
}
