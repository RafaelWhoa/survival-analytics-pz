local json = require("json")

local API_URL = "http://localhost:5000/api/events"

local function sendEvent(eventType, payload)
    payload["eventType"] = eventType
    payload["timestamp"] = os.time()

    local body = json.encode(payload)

    local request = {
        request.url = API_URL,
        request.method = "POST",
        request.body = body,
        request.headers = {
            ["Content-Type"] = "application/json",
        },
    }

    local success = getCore():getServer():SendHTTPRequest(request)

    if not success then
        print("Failed to send event: " .. eventType)
    end
end

Events.OnPlayerLogin.Add(function(player)
    sendEvent("login", {
        username = player:getUsername(),
        steamId = player:toString(getSteamID()),
        x = player:getX(),
        y = player:getY(),
        z = player:getZ(),
    })
end)

Events.OnPlayerLogout.Add(function(player)
    sendEvent("logout", {
        username = player:getUsername(),
        steamId = player:toString(getSteamID()),
    })
end)

Events.OnPlayerDeath.Add(function(player)
    sendEvent("death", {
        username = player:getUsername(),
        steamId = player:toString(getSteamID()),
        x = player:getX(),
        y = player:getY(),
        z = player:getZ(),
        health = player:getHealth(),
        hoursSurvived = player:getHoursSurvived(),
    })
end)