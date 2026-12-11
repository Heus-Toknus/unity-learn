# 17　打包成 Windows 程序

打包是把这一份项目变成一台没装 Unity 的 Windows 电脑也能玩的程序。打出来的是游戏，不是编辑器。你以后改软风原野，仍然打开 Hub 里的项目，不是去改那个 exe。

## 它是什么

Windows 上你得到的是一个 `.exe`，旁边还有一个同名的 `_Data` 文件夹，里面是场景、模型、声音。两个要放在一起。只把 exe 拷走，双击会打不开或马上退出。

哪些关卡会进这个程序，看打包用的场景列表，不看 Project 里有多少个 `.unity` 文件。列表里没勾上的场景不会出现。列表里的第一个勾选场景，是玩家启动时进入的那一关。

玩家看到的名字是 **Product Name**，在 **Edit > Project Settings > Player** 里。exe 的文件名常常和它一致。这里可以写成练习用的名字，不必写个人姓名。

## 在哪里点

先确认模块。如果构建时提示缺少 Windows Build Support：打开 Unity Hub，**Installs**，这一版编辑器右边的齿轮，**Add modules**，勾上 **Windows Build Support**，装完再回到项目。

Unity 2022：

1. **File > Build Settings**
2. Platform 选 **PC, Mac & Linux Standalone**
3. Target Platform 选 **Windows**，Architecture 选 **x86_64**（64 位）
4. 点 **Add Open Scenes**，把正在编辑的草地场景加进 **Scenes In Build**，并勾上
5. 点 **Build**，选一个空文件夹。不要选项目自己的 `Assets` 文件夹
6. 等它跑完，到那个文件夹里找 exe 和 `_Data`

Unity 6 的菜单多半是 **File > Build Profiles**。选 **Windows**，需要的话先 **Switch Platform**。场景列表在这个配置里，同样要把草地场景勾上，再 **Build** 到一个空文件夹。

**Development Build** 先不要勾。那是带调试信息的包，更大，给你自己查问题用。平时打一个普通包即可。

## 改了它，游戏里变什么

- 场景没进列表：编辑器里按播放能玩，双击 exe 进的是别的关，或者是一个空场景
- 列表里草地不是第一个：玩家启动时先看到菜单或另一关。想一打开就是草地，把草地勾到第一位
- Product Name 改了：窗口标题和默认的 exe 名字变，场景里的人不会变
- 换了输出文件夹再打一次：得到另一份拷贝。旧文件夹里的 exe 还是上一次的内容
- 你在打完包之后又改了场景：exe 不会自动更新。要再打一次包，它才包含新的位置和脚本

脚本里的报错，打包之后没有编辑器里的 Console。所以先在编辑器里播放，把红字处理掉，再打包。打包窗口自己的报错会写在编辑器的 Console 里，也写在构建结束的提示里。

## AI 项目里怎么认

- “Add the scene to Scenes In Build” → 2022 的 Build Settings，或 Unity 6 的 Build Profile 场景列表
- “Build a Windows x86_64 player” → 64 位 Windows 包
- “Ship the exe together with the Data folder” → exe 和 `_Data` 必须在一起
- “Don't build into the Assets folder” → 输出到项目外面的空目录，避免把包再导入成资源
- Player Settings 里的 **Company Name**、图标、分辨率：都是这个包的外皮。AI 让你改图标，是在 Player Settings 的 Icon，不是改一张草地贴图

## 看完可以自测

把练习场景加进打包列表并勾上。打到一个空文件夹，确认里面同时有 exe 和 `_Data`。双击 exe，能看到和 Game 窗口里同一关的画面。这一步要你自己的电脑上有带 Windows 构建模块的 Unity，本仓库没法替你完成这次点击。
