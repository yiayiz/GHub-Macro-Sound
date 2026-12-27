-- GHubMacroSound.lua
-- Toggles a G HUB macro loop with one mouse button and sends start/stop
-- signals to GHubMacroSound.exe so it can play a short start/stop tone.
--
-- F13 and F14 are internal signal keys consumed by GHubMacroSound.exe.
-- They are not meant for other applications.
--
-- Setup:
-- 1. Create a G HUB macro named "F2Loop" with repeat type "Toggle".
--    Do not bind this macro to any button.
-- 2. Remove the original macro binding from the mouse button used below.
-- 3. Paste this script into the G HUB profile Lua editor and save it.
-- 4. If needed, uncomment OutputLogMessage below, press the button once,
--    and check the reported arg value. Set TOGGLE_BUTTON to that value.

local TOGGLE_BUTTON = 11
local MACRO_NAME = "F2Loop"
local DEBOUNCE_MS = 150

local running = false
local lastToggle = -DEBOUNCE_MS

local function sendSignal(key)
    PressKey(key)
    ReleaseKey(key)
end

function OnEvent(event, arg)
    -- OutputLogMessage("event=%s arg=%s\n", event, arg)

    if event == "MOUSE_BUTTON_PRESSED" and arg == TOGGLE_BUTTON then
        local now = GetRunningTime()
        if now - lastToggle < DEBOUNCE_MS then
            return
        end
        lastToggle = now

        running = not running
        if running then
            PlayMacro(MACRO_NAME)
            sendSignal("f13")
        else
            AbortMacro()
            sendSignal("f14")
        end
    end
end
