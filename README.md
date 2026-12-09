# Randomia

Experimental procedural 2D sandbox built with C# and MonoGame.

## Purpose

This independent prototype explores procedural world generation, chunk loading and 2D gameplay. A horizontally streamed tile world, procedural terrain, collision, a camera, a minimap, and prototype inventory and status panels.

## Run locally

.NET 8 SDK, NuGet access, MonoGame DesktopGL 3.8.x (restored from NuGet), and the Consolas font to build the local content pipeline. Windows was used to verify compilation.

    dotnet build Randomia.csproj
    dotnet run --project Randomia.csproj

A / D to move, Space to jump, Left Shift to run, I for inventory, E for status and Y for chat.

## Project timeline and status

The earliest available local commit and the selected source baseline are dated 2026-01-26. This is an experimental portfolio snapshot; no support or release schedule is promised.

Build verified on Windows: no errors or warnings. Gameplay was not tested.

This is a source snapshot with a new Git history. It omits the previous icon assets and all compiled content.

## Permissions

The author's original source is visible for review. Use, modification or redistribution requires prior written permission by email from [Sherlott Silva](https://github.com/iSherlott), subject to any conditions specified in that permission. Third-party dependencies and tools remain subject to their own licenses.