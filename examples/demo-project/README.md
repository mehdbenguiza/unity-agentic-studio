# Demo project

Three editor scripts that run the tools package in a real Unity editor and check every result with assertions:
- **Eval 03** (scoped bulk edit + rollback);
- a **light-leak scan**;
- a GIF of the run.

## Run it

```powershell
# 1. Create an empty Unity project (2022.3+; tested with 6000.3.23f1, Built-in pipeline)
& "<Unity>/Editor/Unity.exe" -batchmode -quit -createProject "C:\temp\agentic_demo"

# 2. Add the package to C:\temp\agentic_demo\Packages\manifest.json, under "dependencies":
#    "com.agentic-studio.unity-tools": "https://github.com/mehdbenguiza/unity-agentic-studio.git?path=/packages/com.agentic-studio.unity-tools"

# 3. Copy examples/demo-project/Assets/Editor into C:\temp\agentic_demo\Assets\Editor

# 4. Run (renders off-screen; do not pass -nographics)
$env:AGENTIC_DEMO_OUT = "C:\temp\agentic_demo_out"
& "<Unity>/Editor/Unity.exe" -batchmode -projectPath "C:\temp\agentic_demo" -executeMethod AgenticDemo.Demo.Run -logFile "C:\temp\demo.log"
```

The exit code is `0` when every check passes and `2` otherwise. The output folder contains:
- `demo_log.txt`;
- the captures in `eval03/` and `leak/`;
- the rollback logs in `rollback/`;
- `scoped-edit-demo.gif`.

The scripts create scenes and materials under `Assets/Demo/` in that **throwaway** project only.
