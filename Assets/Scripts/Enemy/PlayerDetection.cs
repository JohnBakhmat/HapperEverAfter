using UI;

using UnityEngine;

public class PlayerDetection
{
    private float detectionProgress = 0f;
    private float detectionThreshold = 1f;
    public DetectionState detectionState = DetectionState.Lost;

    [SerializeField]
    private DetectionUI detectionUI;

    public void AddDetectionProgress(float amount)
    {
        detectionProgress += amount;
        if (detectionProgress >= detectionThreshold)
        {
            detectionState = DetectionState.Detected;
        }
        else if (detectionProgress > 0f)
        {
            detectionState = DetectionState.Suspicious;
        }

        detectionUI.SetDetectionProgress(detectionProgress / detectionThreshold);
    }

    public void ForgetDetectionProgress(float amount)
    {
        detectionProgress -= amount;
        if (detectionProgress < 0f)
        {
            detectionProgress = 0f;
        }
        if (detectionProgress < detectionThreshold)
        {
            detectionState = DetectionState.Lost;
        }

        detectionUI.SetDetectionProgress(detectionProgress / detectionThreshold);
    }

    public void ResetDetectionProgress()
    {
        detectionProgress = 0f;
        detectionState = DetectionState.Lost;

        detectionUI.SetDetectionProgress(detectionProgress / detectionThreshold);
    }
}

public enum DetectionState
{
    Lost,
    Suspicious,
    Detected,
}
