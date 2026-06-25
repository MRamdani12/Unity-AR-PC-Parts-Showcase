# 🖥️ PC Parts AR — An Augmented Reality Introduction to PC Components

An interactive augmented reality application built with **Unity** and **Vuforia** that lets users explore and learn about PC parts through AR. Point your camera at a marker and see 3D PC components come to life!

## 📸 Screenshots

<!-- Add your screenshot filenames below. Example: ![Screenshot](images/screenshot1.png) -->

|                                              |                                          |
| -------------------------------------------- | ---------------------------------------- |
| ![Inside Unity](images/unity-screenshot.png) | ![Motherboard](images/motherboard.jpeg)  |
| -------------------------------------------- | ---------------------------------------- |
| ![PSU](images/PSU.jpeg)                      | ![GPU](images/GPU.jpeg)                  |
| -------------------------------------------- | ---------------------------------------- |
| ![NIC](images/NIC.jpeg)                      | ![HDD](images/HDD.jpeg)                  |
| -------------------------------------------- | ---------------------------------------- |

---

## 📋 Prerequisites

Before getting started, make sure you have the following installed:

- [Unity Hub](https://unity.com/download)
- **Unity 6000.4.7f1** (recommended) — install via Unity Hub. You may use a different version, but see the note below.
- A **Vuforia Developer Account** — sign up at [developer.vuforia.com](https://developer.vuforia.com) to get your license key

---

## 🚀 Installation & Setup

### 1. Get the Project

Clone or download this repository to your local machine:

```bash
git clone https://github.com/MRamdani12/Unity-AR-PC-Parts-Showcase.git
```

Or click **Code → Download ZIP** on GitHub, then extract it to a folder of your choice.

---

### 2. Add the Project to Unity Hub

1. Open **Unity Hub**
2. Click the **Add** button (or **Add project from disk**)
3. Navigate to the folder you just cloned/extracted and select it
4. The project will now appear in your Unity Hub project list

---

### 3. Open the Project (Version Mismatch)

Click on the project in Unity Hub to open it.

> ⚠️ **Version Mismatch Warning**
> If Unity detects that the project was made with a different version than the one you have installed, it will show a warning. You can safely click **Continue** to open it with your own version.
>
> Keep in mind: using a significantly newer version of Unity may cause some things to break (deprecated packages, API changes, etc.). If you run into issues, try installing **Unity 6000.4.7f1** via Unity Hub for the best compatibility.

---

### 4. Add the Vuforia Image Target Database

The image target textures are already included in the project at:

```
Assets/Editor/Vuforia/ImageTargetTextures/PcParts
```

However, you still need to download and import the database from the Vuforia Developer Portal so Unity can recognize the targets:

1. Log in to [developer.vuforia.com](https://developer.vuforia.com)
2. Go to **Target Manager** and open your database (e.g. `Learn_Vuforia`)
3. Click **Download Database (All)**
4. Select **Unity Editor** as the format and download the `.unitypackage` file
5. Back in Unity, go to **Assets → Import Package → Custom Package** and select the downloaded file
6. Import all files when prompted
   > ✅ Your database contains 5 image targets: `nic`, `hardisk`, `psu`, `motherboard`, and `gpu` — all set to Active.

---

### 5. Add Your Vuforia License Key

Once the project is open and you're inside the Unity Editor (the main screen with the **Scene view** — the big box in the middle showing your 3D scene):

1. In the **Hierarchy** panel, find and click on the **AR Camera** (or `VuforiaBehaviour`) object
2. In the **Inspector** panel, locate the **Vuforia Behaviour** component
3. Click **Open Vuforia Engine configuration** or find the **App License Key** field
4. Paste your Vuforia license key into the field
   > 🔑 Don't have a key yet? Get one for free at [developer.vuforia.com](https://developer.vuforia.com) → **Develop → License Manager → Get Development Key**

---

## ▶️ Running the App

After adding your Vuforia key:

1. Open the main scene if it isn't already open (check the `Assets/Scenes` folder)
2. Press the **Play ▶** button at the top of the Unity Editor to run it in the editor
3. To build for a device, go to **File → Build Settings**, select your target platform, and click **Build and Run**

---

## 🛠️ Built With

- [Unity 6000.4.7f1](https://unity.com/) — Game engine
- [Vuforia Engine](https://developer.vuforia.com/) — AR SDK for image target tracking

---

## 📄 License

This project is for educational purposes. Feel free to use and modify it for your own learning.
