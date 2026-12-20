-- Run with Lua 5.4 from the launcher repository root. The production script
-- runs unchanged against a frame stream and an in-memory marker directory.
local function simulate(mode, frames, gate)
    local signals, index, paused = {}, 1, false
    local env = setmetatable({
        os = { getenv = function(k) return k == "SOTN_RACE_MODE" and mode or "test" end },
        io = { open = function(path, access)
            local name = path:match("test/(.*)")
            if access == "w" then
                signals[name] = (signals[name] or 0) + 1
                return { close = function() end }
            end
            local value = gate[name]
            if name == "stop" and signals.finish and index == #frames then value = "stop" end
            if value then return {read = function() return value end, close = function() end} end
        end },
        gui = {text = function() end, addmessage = function(msg) signals.last = msg end},
        client = {
            pause = function() paused = true end,
            unpause = function() paused = false end,
            exit = function() signals.exit = true end
        },
        emu = {
            getsystemid = function() return "PSX" end,
            framecount = function() return index end,
            frameadvance = function()
                assert(not paused)
                index = index + 1
                assert(index <= #frames, "No goal detected")
            end,
            yield = function()
                assert(paused and signals.ready and not signals.running)
                gate.gate = "GO"
            end
        },
        mainmemory = {
            read_u8 = function(address) return frames[index][address] or 0 end,
            read_s32_le = function(address) return frames[index][address] or 0 end,
            read_s16_le = function(address) return frames[index][address] or 0 end
        }
    }, {__index = _G})
    assert(loadfile("SotNRandomizerLauncher/baseFiles/OnlineRace.lua", "t", env))()
    assert(signals.connected == 1 and not paused)
    return signals, index
end

local function frame(x, y, seconds, hp)
    return {[0x03C734]=2, [0x0730B0]=x, [0x0730B4]=y, [0x097C38]=seconds, [0x076ED6]=hp}
end
local start = frame(0, 2, 3, 0)
local live = frame(31, 30, 20, 800)
local dead = frame(31, 30, 21, 0)
local stream = {
    {}, live, dead, start,                 -- pre-start events
    frame(0, 1, 9, 20), frame(0, 1, 10, 0), -- prologue
    frame(31, 32, 15, 500), frame(31, 32, 16, 0), -- Shaft
    frame(30, 30, 17, 500), dead,         -- room transition
    live, dead
}
local result, index = simulate("bizhawk", stream, {})
assert(index == #stream and result.ready == 1 and result.running == 1 and result.finish == 1)
result = simulate("bizhawk", {start}, {stop = "stop"})
assert(result.ready and not result.running and not result.finish)
local win = frame(0, 2, 54, 0)
win[0x03CA28] = 154
local boss = {start, frame(0, 2, 10, 600), frame(0, 2, 30, 0), frame(0, 2, 40, 500), win}
result, index = simulate("prologue", boss, {})
assert(index == #boss and result.finish == 1)
table.insert(boss, live)
table.insert(boss, dead)
result, index = simulate("bizhawk", boss, {})
assert(index == #boss and result.finish == 1)
for i = 1, 165 do table.insert(boss, dead) end
result = simulate("bizhawk", boss, {["notice-1"]="Red finished #1", ["notice-2"]="Blue finished #2"})
assert(result.finish == 1 and result.last == "Blue finished #2")
print("Online race Lua checks passed")
