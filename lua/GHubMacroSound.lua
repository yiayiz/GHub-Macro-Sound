-- GHubMacroSound.lua
-- Toggles G HUB macro loops with mouse buttons and sends start/stop
-- signals to GHubMacroSound.exe so it can play a short start/stop tone.
--
-- F13 and F14 are internal signal keys consumed by GHubMacroSound.exe.
-- They are not meant for other applications.
--
-- Setup:
-- 1. Create G HUB macros named "F2Loop" and "F3LOOP" with repeat type "Toggle".
--    Do not bind these macros to any button.
-- 2. Remove the original macro binding from the mouse buttons used below.
-- 3. Paste this script into the G HUB profile Lua editor and save it.
-- 4. If needed, uncomment OutputLogMessage below, press a button once,
--    and check the reported arg value. Set TOGGLE_BUTTON_F2 / TOGGLE_BUTTON_F3
--    to the values you see.
--
-- Defaults are for Logitech G604:
--   G11 (upper side button) -> F2Loop
--   G10 (lower side button) -> F3LOOP

local TOGGLE_BUTTON_F2 = 11
local MACRO_NAME_F2 = "F2Loop"
local TOGGLE_BUTTON_F3 = 10
local MACRO_NAME_F3 = "F3LOOP"
local DEBOUNCE_MS = 150
local SWITCH_DELAY_MS = 30

-- G HUB only allows one script macro to play at a time.
-- active is nil, "F2", or "F3".
local active = nil
local lastToggleF2 = -DEBOUNCE_MS
local lastToggleF3 = -DEBOUNCE_MS

local function sendSignal(key)
    PressKey(key)
    ReleaseKey(key)
end

local function toggleLoop(which, macroName)
    if active == which then
        AbortMacro()
        active = nil
        sendSignal("f14")
        return
    end

    if active ~= nil then
        -- Stop the other loop silently, then start this one with the start tone.
        AbortMacro()
        Sleep(SWITCH_DELAY_MS)
    end

    PlayMacro(macroName)
    active = which
    sendSignal("f13")
end

function OnEvent(event, arg)
    -- OutputLogMessage("event=%s arg=%s\n", event, arg)

    if event == "MOUSE_BUTTON_PRESSED" then
        local now = GetRunningTime()

        if arg == TOGGLE_BUTTON_F2 then
            if now - lastToggleF2 < DEBOUNCE_MS then
                return
            end
            lastToggleF2 = now
            toggleLoop("F2", MACRO_NAME_F2)
        elseif arg == TOGGLE_BUTTON_F3 then
            if now - lastToggleF3 < DEBOUNCE_MS then
                return
            end
            lastToggleF3 = now
            toggleLoop("F3", MACRO_NAME_F3)
        end
    end
end
