# 01　Unity Hub 和新建项目

你做软风原野的时候，已经从 Hub 里打开过一次项目。这一课把那一次拆开：Hub 是什么，项目文件夹里要有什么，新建时模板怎么选。

## 它是什么

Unity Hub 是启动器，不是引擎本身。引擎是某一版编辑器，比如 2022.3 或 Unity 6。Hub 负责三件事：安装编辑器、记住你的项目、用合适的版本把项目打开。

一个项目就是一个文件夹。别人说“把项目发我”，指的是这个文件夹，不是某一张截图，也不是单个场景。

文件夹里至少要有这两样，Hub 才认得它是 Unity 项目：

- `Assets`：模型、场景、脚本、材质都在这里
- `ProjectSettings`：这个项目用哪一版编辑器、画质、输入、打包设置

只有 `Assets`、没有 `ProjectSettings`，Hub 打不开。

## 在哪里点

1. 打开 **Unity Hub**。
2. 左边 **Projects（项目）**：你做过的项目列在这里。软风原野如果在这张列表里，点它就会用当时的编辑器版本打开。
3. 列表里没有：点 **Open（打开）**，选中那个同时含有 `Assets` 和 `ProjectSettings` 的文件夹。选到 `Assets` 里面会打不开，要选它的上一级。
4. 新建练习项目：点 **New project（新建项目）**。
   - 先看右上角或模板页上的编辑器版本，选你已经装好的那一版。
   - 模板选 **3D (URP)**。这是现在做三维小游戏最常见的起点。
   - 名字和保存位置自己定。不要建在软风原野那个文件夹里面。
5. 编辑器版本不够、或 Hub 提示缺模块：到 **Installs（安装）**，在那一版右边的齿轮里 **Add modules（添加模块）**。以后要打 Windows 包，需要 **Windows Build Support**。

项目用的编辑器版本写在 `ProjectSettings/ProjectVersion.txt` 里。Hub 发现版本不一致时，会问你要不要换一个已安装的版本打开。差一个小版本通常能开。AI 指定了 2022，就用 2022 这一支，不要拿差很远的版本硬开。

## 改了它，游戏里变什么

- 换模板，新项目的默认画质和材质种类会变。URP 项目的材质走通用渲染管线；老的 **3D** 或 **3D (Built-in)** 模板用内置管线，材质菜单名字不一样。游戏内容不会自动出现，模板只决定空场景的起点。
- **HDRP** 那个模板又重又吃配置，草地走路用不到。
- 改项目文件夹的位置，只是换硬盘上的地方，场景里的东西不变。用资源管理器整个搬走可以，不要只拷走一半。

怎么分辨你打开的到底是 URP 还是内置管线：菜单 **Edit > Project Settings > Graphics**。**Scriptable Render Pipeline Settings** 里有一个资源，就是 URP（或 HDRP）。那里是空的，就是内置管线。AI 说 “this project uses URP”，就是在说这个格子。

## AI 项目里怎么认

- 它让你 “open the folder that contains Assets and ProjectSettings”：用 Hub 的 Open，选那一层文件夹。
- 它让你 “create a new 3D URP project”：Hub 里 New project，模板 3D (URP)。
- 它提到 `ProjectVersion.txt`：那是编辑器版本，不是游戏版本号。游戏给玩家看的名字在 Player Settings 里，第 17 课再说。
- 解压 AI 给的压缩包后，如果只有脚本和说明、没有 `Assets` 与 `ProjectSettings`，那不是一个能直接打开的项目。把脚本拖进你自己的项目即可，[示例脚本](../sample/说明.md) 就是这种。

## 看完可以自测

打开 Hub 的项目列表，指出软风原野用的是哪一版编辑器。再新建一个练习用的 3D (URP) 项目，确认文件夹里有 `Assets` 和 `ProjectSettings`。
