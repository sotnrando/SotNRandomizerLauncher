-- Test both the Windows named pipe and the Linux relay using the same script.
for _, linux in ipairs({false, true}) do
    local log, index, retries = {}, 1, 0
    local frames = {
        {[0x097C38]=3}, {[0x097C38]=4,[0x076ed6]=1200}, {[0x097C38]=5}, {}
    }
    local function read(address)
        if address == 0x03C734 then return 2 end
        if address == 0x0730B0 then return 31 end
        if address == 0x0730B4 then return 30 end
        return frames[index][address] or 0
    end
    local env = setmetatable({
        os = {getenv=function(k) if linux and k == "SOTN_SPLITS" then return "/tmp/test path" end end},
        io = {open=function(path, access)
            assert(access == "ab" and path == (linux and "/tmp/test path" or "//./pipe/LiveSplit"))
            if not linux and retries < 15 then return nil end
            return { write=function(_, cmd) table.insert(log, cmd) end, flush=function() end }
        end},
        memory = {readbyte=read, read_s16_le=read, read_s32_le=read},
        emu = {frameadvance=function()
            if not linux and retries < 15 then retries = retries + 1 return end
            index = index + 1
            if index > #frames then coroutine.yield("done") end
        end}
    }, {__index=_G})
    local script = assert(loadfile("SotNRandomizerLauncher/baseFiles/PSX-Autosplitter.lua", "t", env))
    local ok, result = coroutine.resume(coroutine.create(script))
    assert(ok and result == "done", result)
    assert(table.concat(log) == "reset\r\nstarttimer\r\nsplit\r\nreset\r\n", table.concat(log))
end
print("Autosplitter checks passed")
