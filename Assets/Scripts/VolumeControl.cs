using UnityEngine;
using UnityEngine.UI;

public class VolumeControl : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider; // Kéo Slider từ Inspector vào đây

    private void Start()
    {
        // Gán giá trị mặc định cho Slider bằng âm lượng đã lưu hoặc mặc định là 1
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        volumeSlider.value = savedVolume;
        AudioListener.volume = savedVolume;

        // Lắng nghe sự thay đổi của Slider
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    private void SetVolume(float volume)
    {
        // Cập nhật âm lượng tổng thể
        AudioListener.volume = volume;

        // Lưu giá trị âm lượng
        PlayerPrefs.SetFloat("Volume", volume);
        PlayerPrefs.Save();
    }
}
