set GEN_CLIENT=..\Tools\LubanTool\Tools\Luban\Luban.dll
set CONF_ROOT=..\Tools\LubanTool\DataTbles

dotnet %GEN_CLIENT% ^
    -t all ^
    -c cs-simple-json ^
    -d json ^
    --conf %CONF_ROOT%\luban.conf ^
    -x outputCodeDir=.\LubanScripts\Luban^
    -x outputDataDir=.\StreamingAssets\Luban
pause
