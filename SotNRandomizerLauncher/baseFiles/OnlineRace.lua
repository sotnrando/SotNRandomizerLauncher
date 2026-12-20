-- Launched only by Online Races. Each emulator inherits its own temporary
-- directory. No network access, credentials, ROM writes or LiveSplit required.
local dir = assert(os.getenv("SOTN_RACE_DIR"), "Start from Online Races") .. "/"
local mode = os.getenv("SOTN_RACE_MODE")
local function signal(name)
    local f = assert(io.open(dir .. name, "w"))
    f:close()
end
local function read(name)
    local f = io.open(dir .. name, "r")
    if not f then return end
    local s = f:read("*l")
    f:close()
    return s
end

assert(emu.getsystemid() == "PSX", "Expected PSX")
signal("connected")
-- Start and final boss checks adapted from the bundled PSX-Autosplitter.lua
-- by TalicZealot. Read the core's main RAM, independent of Hex Editor selection.
local byte = mainmemory.read_u8
local function fresh()
    if byte(0x03C734) ~= 2 or byte(0x097C30) ~= 0 or byte(0x097C34) ~= 0 then return false end
    local sec = byte(0x097C38)
    return sec == 3 or (sec == 0 and byte(0x0730B0) == 2 and byte(0x0730B4) == 38 and byte(0x097C3C) > 10)
end
while not fresh() do
    if emu.framecount() % 30 == 0 and read("stop") then return end
    gui.text(6, 6, "Online race   |   Start a new game")
    emu.frameadvance()
end

client.pause()
signal("ready")
while true do
    local status = read("gate")
    if read("stop") then client.unpause() return end
    if status == "GO" then break end
    client.pause()
    gui.text(6, 6, status or "Waiting for racers...")
    emu.yield()
end
client.unpause()
signal("running")

-- DraculaPrologue in PSX-Autosplitter.lua is a Time Attack entry. It stays
-- zero through the first transformation. Arm it only on a fresh prologue.
local function inPrologue()
    return byte(0x0730B0) <= 1 and byte(0x0730B4) <= 2
end
local function prologueTime()
    return mainmemory.read_s32_le(0x03CA28)
end
-- Keep listening after our own goal so we see the rest of the field finish.
local nextNotice, nextCheck = 1, 0
local function notices()
    local frame = emu.framecount()
    if frame < nextCheck then return end
    local message = read("notice-" .. nextNotice)
    if message then
        gui.addmessage(message)
        nextNotice = nextNotice + 1
    end
    nextCheck = frame + (message and 150 or 15)
end
local armed = mode == "prologue" and inPrologue() and prologueTime() == 0
local previous
while true do
    if emu.framecount() % 30 == 0 and read("stop") then return end
    notices()
    local playing = byte(0x03C734) == 2
    local room = mode == "bizhawk" and playing and byte(0x0730B0) + byte(0x0973F1) == 31
        and byte(0x0730B4) + byte(0x0973F5) == 30
    local hp = room and mainmemory.read_s16_le(0x076ED6) or nil
    local killed = hp and previous and previous > 0 and previous < 9999 and hp <= 0
    local prologueCleared = armed and playing and inPrologue() and prologueTime() > 0
    if killed or prologueCleared then
        signal("finish")
        gui.addmessage("Goal detected! Check the launcher for results.")
        while not read("stop") do
            notices()
            for i = 1, 15 do emu.frameadvance() end
        end
        return
    end
    previous = hp
    emu.frameadvance()
end
