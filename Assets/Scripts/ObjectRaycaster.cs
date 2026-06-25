using UnityEngine;
using TMPro;
using UnityEngine.Video;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class ObjectRaycaster : MonoBehaviour
{
  [Header("UI")]
  [SerializeField] TextMeshPro partDescription;

  [Header("Click Sound Effect")]
  [SerializeField] AudioClip lineSoundEffect;
  [SerializeField] AudioClip buttonSoundEffect;
  [SerializeField] AudioClip backButtonSoundEffect;
  [SerializeField] AudioSource audioSource;


  [Header("PC Parts")]
  [SerializeField] List<GameObject> parts;

  [Header("Groups (Empty Parents)")]
  [SerializeField] List<GameObject> groups;

  [Header("Videos")]
  [SerializeField] VideoClip motherboardVideo;
  [SerializeField] VideoClip cpuVideo;
  [SerializeField] VideoClip nvmeVideo;
  [SerializeField] VideoClip pcieVideo;
  [SerializeField] VideoClip ramVideo;
  [SerializeField] VideoClip cmosVideo;
  [SerializeField] VideoClip pchVideo;

  [Header("Typing Effect")]
  [SerializeField] float typingSpeed;
  private Coroutine typingCoroutine;

  Vector2 pos;
  private int typingId = 0;
  private VideoPlayer currentVideoPlayer;
  private GameObject currentVideoPlayerButton;

  private Dictionary<GameObject, Vector3> defaultPositions = new Dictionary<GameObject, Vector3>();
  private Dictionary<Renderer, Color> originalColors = new Dictionary<Renderer, Color>();
  private Dictionary<string, GameObject> tagToGroup = new Dictionary<string, GameObject>();

  void Start()
  {
    foreach (GameObject part in parts)
    {
      defaultPositions[part] = part.transform.localPosition;
    }
    foreach (GameObject group in groups)
    {
      SaveOriginalColors(group);
      tagToGroup[group.tag] = group;
    }
    ColorUtility.TryParseHtmlString("#FFFE00", out Color color);
    ChangeGroupColor(tagToGroup["Motherboard"], color);
    RaisePartByTag("Motherboard");
  }

  void Update()
  {
    if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
    {

      pos = Touchscreen.current.primaryTouch.position.ReadValue();
      HandleInput();
    }

    if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
    {
      pos = Mouse.current.position.ReadValue();
      HandleInput();
    }
  }

  // Handling AR Input
  void HandleInput()
  {
    Ray ray = Camera.main.ScreenPointToRay(pos);
    string partText;

    if (Physics.Raycast(ray, out RaycastHit hit))
    {
      string tag = hit.collider.tag;

      currentVideoPlayer = hit.collider.transform.root.GetComponentInChildren<VideoPlayer>();
      currentVideoPlayerButton = hit.collider.transform.root.Find("PartVideo/VideoPlayerButton").gameObject;

      if (tag == "Video Player Motherboard" || tag == "Video Player PSU" || tag == "Video Player GPU")
      {
        PlayClickAudio(buttonSoundEffect, audioSource);

        if (currentVideoPlayer.isPlaying)
        {
          currentVideoPlayerButton.SetActive(true);
          currentVideoPlayer.Pause();
          return;
        }
        else
        {
          currentVideoPlayerButton.SetActive(false);
          currentVideoPlayer.Play();
          return;
        }
      }


      ColorUtility.TryParseHtmlString("#FFFE00", out Color color);

      if (tagToGroup.ContainsKey(tag))
      {
        ResetAllColors();
        ChangeGroupColor(tagToGroup[tag], color); // or dynamic color
      }

      if (tag == "CPU")
      {
        partText = @"The CPU, or Central Processing Unit, is the core computing hardware component in a computer. It converts data into digital signals and performs mathematical operations. The CPU is the primary component that processes signals and enables computation, acting as the brain of any computing device. It fetches instructions from memory, performs the required tasks, and sends the output back to memory.";
        PlayClickAudio(lineSoundEffect, audioSource);
        HandlePartChange(cpuVideo, tag, partText);
        return;
      }
      else if (tag == "NVME M2")
      {
        partText = @"NVMe M.2 is a type of SSD in a compact form factor (M.2) that uses the NVMe protocol and connects via PCIe lanes. Compared to SATA SSDs, NVMe M.2 offers significantly faster read/write speeds because it communicates directly with the CPU without a slow intermediary. It is commonly used for operating systems and demanding applications to achieve faster load times.";
        PlayClickAudio(lineSoundEffect, audioSource);
        HandlePartChange(nvmeVideo, tag, partText);
        return;
      }
      else if (tag == "PCIE Slot")
      {
        partText = @"A PCIe slot is an expansion slot on the motherboard used to install various add-on devices such as graphics cards (GPU), sound cards, network cards, and NVMe SSDs (via adapter or M.2 slot). PCIe comes in several sizes (x1, x4, x8, x16) indicating the number of data lanes, which affects the transfer speed.";
        PlayClickAudio(lineSoundEffect, audioSource);
        HandlePartChange(pcieVideo, tag, partText);
        return;
      }
      else if (tag == "RAM")
      {
        partText = @"RAM stands for Random Access Memory, a type of computer memory used to temporarily store data needed by the processor while running applications or performing tasks. RAM allows data to be read and written at high speed, enabling the computer to run smoothly.";
        PlayClickAudio(lineSoundEffect, audioSource);
        HandlePartChange(ramVideo, tag, partText);
        return;
      }
      else if (tag == "CMOS Battery")
      {
        partText = @"The CMOS battery is a small coin-type battery on the motherboard that stores BIOS/UEFI settings, including the date, time, and hardware configuration. If the battery runs out, these settings will reset to default and the system clock will restart every time the computer is turned off.";
        PlayClickAudio(lineSoundEffect, audioSource);
        HandlePartChange(cmosVideo, tag, partText);
        return;
      }
      else if (tag == "Platform Controller Hub")
      {
        partText = @"The PCH, or chipset, is the communication hub on the motherboard that connects the CPU to various devices such as USB, SATA, additional PCIe lanes, audio, and networking. The chipset determines the features available on the motherboard (such as the number of USB ports or overclocking support) and plays a key role in overall system performance and compatibility.";
        PlayClickAudio(lineSoundEffect, audioSource);
        HandlePartChange(pchVideo, tag, partText);
        return;
      }
      else if (tag == "Motherboard")
      {
        partText = @"The motherboard, also known as the mainboard, is the main circuit board that connects all the core components of a computer. This includes the CPU (Central Processing Unit), RAM (Random Access Memory), graphics card, and storage devices such as a hard drive or SSD (Solid State Drive). The motherboard also provides connections for input and output devices such as the keyboard, mouse, and monitor.";
        PlayClickAudio(lineSoundEffect, audioSource);
        HandlePartChange(motherboardVideo, tag, partText);
        return;
      }

    }
  }

  // HandlePartChange
  void HandlePartChange(VideoClip video, string tag, string text)
  {
    if (typingCoroutine != null)
    {
      StopCoroutine(typingCoroutine);
    }

    typingId++;
    typingCoroutine = StartCoroutine(TypeText(text, typingId));
    currentVideoPlayerButton.SetActive(true);
    StartCoroutine(LoadFirstFrame(video));

    RaisePartByTag(tag);
  }

  // Color Hightlights
  void ChangeGroupColor(GameObject parent, Color color, float intensity = 10f)
  {
    Renderer[] renderers = parent.GetComponentsInChildren<Renderer>();

    foreach (Renderer rend in renderers)
    {
      rend.material = new Material(rend.material);

      // Enable emission
      rend.material.EnableKeyword("_EMISSION");

      // Multiply color by intensity (this makes it glow stronger)
      Color finalColor = color * intensity;

      if (rend.material.HasProperty("_EmissionColor"))
      {
        rend.material.SetColor("_EmissionColor", finalColor);
      }
    }
  }

  void SaveOriginalColors(GameObject parent)
  {
    Renderer[] renderers = parent.GetComponentsInChildren<Renderer>();

    foreach (Renderer rend in renderers)
    {
      // ✅ SAVE EMISSION TOO
      if (!originalColors.ContainsKey(rend))
      {
        if (rend.material.HasProperty("_EmissionColor"))
          originalColors[rend] = rend.material.GetColor("_EmissionColor");
      }
    }
  }

  void ResetAllColors()
  {
    foreach (var pair in originalColors)
    {
      Renderer rend = pair.Key;
      Color color = pair.Value;

      if (rend.material.HasProperty("_EmissionColor"))
      {
        rend.material.SetColor("_EmissionColor", color);
      }
    }
  }

  void RaisePartByTag(string tag)
  {
    ResetAll();

    foreach (GameObject part in parts)
    {
      if (part.CompareTag(tag))
      {
        StartCoroutine(MoveToPosition(part.transform, defaultPositions[part] + new Vector3(0f, 0.03f, 0f), 0.3f));
      }
    }
  }

  void ResetAll()
  {
    foreach (GameObject part in parts)
    {
      StartCoroutine(MoveToPosition(part.transform, defaultPositions[part], 0.3f));
    }
  }

  // Sound Effect
  void PlayClickAudio(AudioClip audio, AudioSource audioSource)
  {
    if (audioSource != null && audio != null)
    {
      audioSource.PlayOneShot(audio);
    }
  }

  // Animation Effect
  IEnumerator TypeText(string fulltext, int id)
  {
    partDescription.text = "";

    foreach (char character in fulltext)
    {
      if (id != typingId) yield break;

      partDescription.text += character;
      yield return new WaitForSeconds(typingSpeed);
    }
  }

  IEnumerator MoveToPosition(Transform target, Vector3 endPos, float duration)
  {
    Vector3 startPos = target.localPosition;
    float time = 0f;

    while (time < duration)
    {
      time += Time.deltaTime;
      float t = time / duration;


      t = Mathf.SmoothStep(0f, 1f, t);

      target.localPosition = Vector3.Lerp(startPos, endPos, t);
      yield return null;
    }

    target.localPosition = endPos;
  }

  IEnumerator LoadFirstFrame(VideoClip clip)
  {
    currentVideoPlayer.Stop();

    currentVideoPlayer.clip = null;
    currentVideoPlayer.clip = clip;

    currentVideoPlayer.Prepare();

    while (!currentVideoPlayer.isPrepared)
    {
      yield return null;
    }

    currentVideoPlayer.Play();
    currentVideoPlayer.Pause();
  }
}
