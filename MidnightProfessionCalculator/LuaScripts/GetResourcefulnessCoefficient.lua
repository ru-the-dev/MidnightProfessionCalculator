local transaction = ProfessionsFrame.CraftingPage.SchematicForm
local operationInfo = transaction:GetRecipeOperationInfo()

local function GetResourcefulnessCoefficient(operationInfo)
   local stat = operationInfo.bonusStats[1];
   
   if stat.bonusStatName ~= "Resourcefulness" then
      error("No resourcefulness detected");   
   end
   
   return stat.ratingPct / stat.bonusStatValue
end

DevTools_Dump(GetResourcefulnessCoefficient(operationInfo));