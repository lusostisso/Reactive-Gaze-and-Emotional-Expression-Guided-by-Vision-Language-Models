# Reactive Gaze and Emotional Expression Guided by Vision-Language Models

Unity project of a virtual character that walks through a low-poly city and uses a Vision-Language Model (VLM) to decide **where to look** and **which facial expression to show**, based on what its head camera sees.

The method, implementation details and results are described in the article:

> **Paper:** [Reactive Gaze and Emotional Expression Guided by Vision-Language Models](https://drive.google.com/file/d/1oYzovd3pintJOc7yyOrQftZV3Fzd8N3r/view?usp=sharing)

This repository is the Unity side of the system. It extends the gaze animation framework of **Júlia Melgaré** (see [Credits](#credits)). The Python server (Qwen2.5-VL + Grounding DINO) is in a separate repository: [`vlm_socket_processator`](https://github.com/lusostisso/vlm_socket_processator).

Author: Luana Rauber Sostisso, VHLab, PUCRS (Escola Politécnica).

## Repository contents

| Path | Content |
|---|---|
| `Assets/Scripts/VLM/` | VLM attention controller (`VLMController`), frame capture and request (`VisionStreamer`, `VisionRequester`) |
| `Assets/Scripts/Face/` | Gaze controller from Melgaré's project (`FaceController`) |
| `Assets/Scenes/Test/Urban Scene.unity` | Scene used in the article |
| `Assets/Characters/Prefabs/Sintel_HEAD_07.prefab` | Character head, including the `VLMHeadCamera` (FOV 60°, attached to the neck) |
| `Assets/NetMQ/` | NetMQ (ZeroMQ for .NET), used to talk to the server |

## Requirements

- Unity **2021.3.8f1** (URP); packages in `Packages/manifest.json`.
- The Python server running locally on `tcp://localhost:5555` (NVIDIA GPU with CUDA).

## Running

1. Start the Python server and wait until it is listening on port 5555.
2. Open the project in Unity and open `Assets/Scenes/Test/Urban Scene.unity`.
3. In the `VisionStreamer` component, check that **Vision Camera** is the character's head camera (`VLMHeadCamera`) and that **Server Address** is `tcp://localhost:5555`.
4. Press Play.

## Known issues

- **Statue model.** The scene uses a statue model (`Assets/estatua`) that exceeds GitHub's file-size limit and is **not included**. Download it [here](https://drive.google.com/file/d/1hr07lApuFW2IMpzXPjt6R0jpmg4HQGrS/view?usp=sharing) and extract it to `Assets/estatua`, keeping the folder structure and the `.meta` files.

## Credits

This project is built on the work of **Júlia Melgaré**, whose project provides the facial animation, the gaze controller (`Assets/Scripts/Face/`) and the urban scene extended here.

- Repository: <https://github.com/Julia-Melgare/unity-antagonistic-controller-facial-animation>
- Publications: <https://julia-melgare.github.io/>

## References

```bibtex
@article{melgare2024reactive,
  author  = {Melgare, Julia and Rohmer, Damien and Musse, Soraia and Cani, Marie-Paule},
  title   = {Reactive Gaze during Locomotion in Natural Environments},
  journal = {Computer Graphics Forum},
  note    = {ACM SIGGRAPH/Eurographics Symposium on Computer Animation (SCA) 2024},
  year    = {2024},
  doi     = {10.1111/cgf.15168}
}

@inproceedings{melgare2025whichway,
  author    = {Melgare, Julia and Montanha, Rubens and Musse, Soraia},
  title     = {Which way do I go? Synthetic Visual Attention Guiding Agents Through Dynamic Environments},
  booktitle = {ACM International Conference on Intelligent Virtual Agents (IVA)},
  year      = {2025},
  doi       = {10.1145/3717511.3747068}
}
```
