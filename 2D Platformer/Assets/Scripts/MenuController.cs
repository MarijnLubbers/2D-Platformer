using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace UI
{
    public class MenuController : MonoBehaviour
    {

        [SerializeField] private VisualTreeAsset _settingsButtonsTemplate;
        private VisualElement _settingsButtons;
        private VisualElement _buttonsWrapper;

        private UIDocument _doc;
        private Button _playButton;
        private Button _settingsButton;
        private Button _exitButton;

        private Label _menuLabel;

        private void Awake()
        {
            _doc = GetComponent<UIDocument>();
            _playButton = _doc.rootVisualElement.Q<Button>("PlayButton");
            _settingsButton = _doc.rootVisualElement.Q<Button>("SettingsButton");
            _exitButton = _doc.rootVisualElement.Q<Button>("ExitButton");
            _buttonsWrapper = _doc.rootVisualElement.Q<VisualElement>("Buttons");
            _menuLabel = _doc.rootVisualElement.Q<Label>("Label");

            _playButton.clicked += PlayButtonOnClicked;
            _settingsButton.clicked += SettingsButtonOnClicked;
            _exitButton.clicked += ExitButtonOnClicked;

            _settingsButtons = _settingsButtonsTemplate.CloneTree();
            var backButton = _settingsButtons.Q<Button>("BackButton");
            backButton.clicked += BackButtonOnClicked;
        }

        private void BackButtonOnClicked()
        {
            _buttonsWrapper.Clear();
            _buttonsWrapper.Add(_playButton);
            _buttonsWrapper.Add(_settingsButton);
            _buttonsWrapper.Add(_exitButton);
            _buttonsWrapper.Add(_menuLabel);
        }

        private void SettingsButtonOnClicked()
        {
            _buttonsWrapper.Clear();
            _buttonsWrapper.Add(_settingsButtons);
        }

        private void ExitButtonOnClicked()
        {
            Application.Quit();
        }

        private void PlayButtonOnClicked()
        {
            SceneManager.LoadScene("Level1");
        }
    }
}
