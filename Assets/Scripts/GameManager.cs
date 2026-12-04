using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Data")]
    [Tooltip("The current value to display, as a fraction of Max Health.")]
    public FloatVariableSO currentHealth;
    public FloatVariableSO maxHealth;
    public TextMeshProUGUI gameOverLabel;
    //[SerializeField] private HandshakeManager handshakeManager;
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void OnApplicationQuit()
    {
        currentHealth.value = maxHealth.value;
    }

    void Update()
    {
        if (currentHealth.value <= 0)
        {
            gameOverLabel.gameObject.SetActive(true);
        }
    }
}
