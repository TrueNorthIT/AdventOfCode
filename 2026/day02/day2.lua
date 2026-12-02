local function partOne(input)
    local result = 0

    for i = 1, string.len(input) do
        local found = false
        local target_letter = string.sub(input,i,i)
        while found == false do
            result = result + 1
            local current_pattern_index = ((result) % string.len(PATTERN)) + 1
            if string.sub(PATTERN,current_pattern_index,current_pattern_index) == target_letter then
                found = true
            end
        end    
    end

    return result
end

-- This is very rushed I hate 1-based indexing
local function partTwo(input)
    local letter_count = {}
    for i = 1, string.len(PATTERN) do
        letter_count[string.sub(PATTERN,i,i)] = 0
    end    

    for i = 1, string.len(input) do
        letter_count[string.sub(input,i,i)] = letter_count[string.sub(input,i,i)] + 1
    end

    local result = 0

    for i = 1, string.len(input) do
        local found = false
        local target_letter = ""
        for i = string.len(PATTERN), 1, -1  do
            local furthest_letter = string.sub(PATTERN,((result + i) % string.len(PATTERN))+1,((result + i) % string.len(PATTERN)) + 1)
            if letter_count[furthest_letter] > 0 then
                target_letter = furthest_letter
                letter_count[furthest_letter] = letter_count[furthest_letter] - 1
                break
            end
        end

        while found == false do
            result = result + 1
            local current_pattern_index = ((result) % string.len(PATTERN)) + 1
            if string.sub(PATTERN,current_pattern_index,current_pattern_index) == target_letter then
                found = true
            end
        end    
    end

    return result
end

PATTERN = "roygbv"

local input_file = io.open("./input.txt","r")

if input_file then
    local input = input_file:read "*a"
    input_file:close()
    print(partOne(input))
    print(partTwo(input))
end    
