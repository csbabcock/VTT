[CmdletBinding()]
param()

# Documentation integrity only: this does not verify rules or runtime behavior.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$catalog = Get-Content -LiteralPath (Join-Path $projectRoot 'docs/PARTY_FEATURE_COVERAGE.md')
$characters = @{ Apateon = 'A'; Gideon = 'G'; Joan = 'J'; Rowan = 'R'; Sergio = 'S' }
$deferred = @('Nightstalker Rapier', 'Ring of Warding Wraiths', 'Cloak of Etherealness',
    'Necklace of Scrying', 'Umbral Gauntlets', "Flamebearer's Amulet", "Vronti's Whip",
    'Time Weaver Stopwatch', 'Spiritforged Longsword')
$seenDeferred = [System.Collections.Generic.HashSet[string]]::new()
$total = 0
$mapRows = @{}
$handoff = Get-Content -LiteralPath (Join-Path $projectRoot 'docs/tasks/2026-12-15-s01a-source-mapping.md')
$totals = @(0, 0, 0, 0)
$excludedSpells = @{
    gideon = 'G-S046','G-S057','G-S058'
    joan = 'J-S084'
    rowan = 'R-S023','R-S034','R-S040','R-S059','R-S060'
}
$expectedGear = @{
    apateon = 'A-I013,A-I009|A-I001|A-I001'
    gideon = 'G-I004,G-I009,G-I005|G-I003,G-I012|'
    joan = 'J-I005,J-I006|J-I001,J-I003|J-I003'
    rowan = 'R-I009,R-I007,R-I005|R-I003|R-I002,R-I003'
    sergio = 'S-I005,S-I011|S-I004|'
}
$duplicateCount = 0
$attunementCount = 0
function Test-PartyProficiencySnapshot($slug, $sheet) {
    $training = $sheet.proficiencies
    $bonus = $sheet.proficiencyBonus
    $skills = @($training.skills) + $training.expertise + $training.halfProficiency
    $skillCount = @{ apateon = 18; gideon = 5; joan = 5; rowan = 4; sergio = 4 }
    if ($bonus -ne 4 -or $training.savingThrows.Count -ne 2 -or
            $skills.Count -ne $skillCount[$slug] -or @($skills | Sort-Object -Unique).Count -ne $skills.Count) {
        throw "Invalid level 9 proficiency markers for $slug"
    }
    $mods = @{}
    foreach ($ability in 'STR','DEX','CON','INT','WIS','CHA') {
        $mods[$ability] = [math]::Floor(($sheet.abilities.$ability - 10) / 2)
    }
    $byAbility = @{
        STR = 'Athletics'
        DEX = 'Acrobatics','Sleight of Hand','Stealth'
        INT = 'Arcana','History','Investigation','Nature','Religion'
        WIS = 'Animal Handling','Insight','Medicine','Perception','Survival'
        CHA = 'Deception','Intimidation','Performance','Persuasion'
    }
    foreach ($ability in $byAbility.Keys) {
        foreach ($skill in $byAbility[$ability]) {
            $value = $mods[$ability]
            if ($skill -in $training.skills) { $value += $bonus }
            if ($skill -in $training.expertise) { $value += 2 * $bonus }
            if ($skill -in $training.halfProficiency) { $value += [math]::Floor($bonus / 2) }
            # Both Apateon PDFs display one extra point. This checks the export only.
            if ($slug -eq 'apateon' -and $skill -eq 'Stealth') { $value += $sheet.stealthBonus.bonus }
            if ($sheet.skillTotals.$skill -ne $value) { throw "$slug PDF skill mismatch for $skill" }
        }
    }
    # Only Gideon's exported saves include his own conscious Aura of Protection.
    foreach ($ability in $mods.Keys) {
        $save = $mods[$ability]
        if ($ability -in $training.savingThrows) { $save += $bonus }
        if ($slug -eq 'gideon') { $save += $mods.CHA }
        if ($sheet.savingThrowTotals.$ability -ne $save) { throw "$slug PDF save mismatch for $ability" }
    }
    $initiative = $mods.DEX
    if ($slug -eq 'apateon') {
        if (($training.expertise -join ',') -ne 'Deception,Persuasion' -or $training.halfProficiency.Count -ne 8) {
            throw 'Apateon expertise or Jack of All Trades mismatch.'
        }
        $initiative += [math]::Floor($bonus / 2)
    }
    if ($slug -eq 'joan') { $initiative += $bonus + $mods.INT }
    if ($sheet.initiative -ne $initiative) { throw "$slug PDF initiative mismatch" }
}

function Test-PartyProficiencySources($fixture, $mappingRows) {
    $sheet = $fixture.sourceSnapshot
    $training = $sheet.proficiencies
    $sources = $fixture.releaseTarget.proficiencySources
    if (Compare-Object $training.languages $fixture.releaseTarget.languages) {
        throw "Language mismatch for $($fixture.characterId)"
    }
    # Check grant ownership separately from the totals. A swap can leave all modifiers unchanged.
    $grants = switch ($fixture.characterId) {
        apateon { @{
            skills = @{ 'A-F003' = 'Deception','Persuasion','Insight'; 'A-F014' = 'Arcana','Intimidation','Medicine'
                        'A-F026' = 'Sleight of Hand','Stealth'; background = 'Acrobatics','Performance' }
            tools = @{ background = 'Disguise Kit','Flute'; 'A-F003' = 'Lute','Lyre','Viol' }
        } }
        joan { @{
            skills = @{ background = 'Arcana','History'; 'J-F019' = 'Insight','Religion'; 'J-F043' = 'Perception' }
            tools = @{ unassigned = "Tinker's Tools" }
        } }
        rowan { @{
            skills = @{ background = 'Athletics','Perception'; 'R-F001' = 'Investigation','Sleight of Hand' }
            tools = @{ background = "Navigator's Tools",'Vehicles (Water)'
                       'R-F001' = "Mason's Tools","Thieves' Tools","Tinker's Tools"
                       'R-F014' = "Calligrapher's Supplies","Cartographer's Tools" }
        } }
        sergio { @{
            skills = @{ background = 'Athletics','Intimidation'; 'S-F003' = 'Acrobatics','Perception' }
            tools = @{ background = 'Vehicles (Land)'; 'S-F014' = "Smith's Tools" }
        } }
        gideon { @{ skills = @{ unassigned = $training.skills }; tools = @{ unassigned = $training.tools } } }
    }
    foreach ($kind in 'skills','tools') {
        $expected = @($training.$kind)
        if ($kind -eq 'skills') { $expected += $training.expertise }
        $assigned = foreach ($group in $sources.$kind.PSObject.Properties) {
            $id = $group.Name
            if (!$grants.$kind.ContainsKey($id) -or (Compare-Object @($grants.$kind[$id]) $group.Value)) {
                throw "Incorrect $kind assignment for $($fixture.characterId) - $id"
            }
            if ($id -notin @('background','unassigned') -and
                    ($id -notmatch '-F\d{3}$' -or !$mappingRows.ContainsKey($id) -or
                    $mappingRows[$id][3] -ne 'Automated')) {
                throw "Invalid $kind source for $($fixture.characterId) - $id"
            }
            $group.Value
        }
        if (@($assigned).Count -ne $expected.Count -or (Compare-Object $expected $assigned)) {
            throw "Missing, duplicate or unexpected $kind for $($fixture.characterId)"
        }
    }
}

function Test-ApateonAdvancement($sheet, $release) {
    $choices = $release.advancement
    if ($choices.bard4Feat -ne 'A-F028' -or ($release.languages -join ',') -ne 'Common,Elvish' -or
            $choices.halfElfIncrease.DEX -ne 1 -or $choices.halfElfIncrease.CON -ne 1 -or
            $choices.halfElfIncrease.CHA -ne 2 -or $choices.bard8Increase.WIS -ne 1 -or
            $choices.bard8Increase.CHA -ne 1) { throw 'Apateon advancement or language mismatch.' }
    $expected = @{ STR = 8; DEX = 15; CON = 13; INT = 8; WIS = 12; CHA = 15 }
    Test-PartyPointBuy Apateon $sheet $release $expected @($choices.halfElfIncrease, $choices.bard8Increase)
}

function Test-JoanAdvancement($sheet, $release) {
    $choices = $release.advancement
    if ($choices.wizard4Feat -ne 'J-F048' -or $choices.harengonIncrease.INT -ne 1 -or
            $choices.harengonIncrease.WIS -ne 2 -or $choices.telekineticIncrease.INT -ne 1) {
        throw 'Joan Harengon or Telekinetic increase mismatch.'
    }
    $expected = @{ STR = 8; DEX = 14; CON = 14; INT = 15; WIS = 12; CHA = 8 }
    Test-PartyPointBuy Joan $sheet $release $expected @($choices.harengonIncrease, $choices.telekineticIncrease)
    foreach ($class in 'Cleric','Wizard') {
        $ability = if ($class -eq 'Cleric') { 'WIS' } else { 'INT' }
        $source = $sheet.spellcasting.$class
        $baseline = $release.castingBaseline.$class
        $modifier = [math]::Floor(($release.abilities.$ability - 10) / 2)
        $attack = $sheet.proficiencyBonus + $modifier
        if ($source.ability -ne $ability -or $source.featureAttack -ne $attack -or
                $source.spellListAttack -ne ($attack + 1) -or $baseline.baseAttack -ne $attack -or
                $baseline.saveDC -ne (8 + $attack) -or $source.saveDC -ne $baseline.saveDC) {
            throw "Joan $class casting mismatch."
        }
    }
}

function Test-PartyPointBuy($name, $sheet, $release, $expected, $increases) {
    $buy = $sheet.pointBuy
    $spent = 0
    foreach ($ability in $expected.Keys) {
        $score = $buy.baseScores.$ability
        if ($score -ne $expected[$ability]) { throw "$name point buy mismatch for $ability" }
        # PointBuyCostTable.CostForScore in CharacterCreationModel.cs, scores 8 through 15.
        $spent += @(0,1,2,3,4,5,7,9)[$score - 8]
        foreach ($increase in $increases) {
            $entry = $increase.PSObject.Properties[$ability]
            if ($null -ne $entry) { $score += $entry.Value }
        }
        if ($score -ne $release.abilities.$ability -or $score -ne $sheet.abilities.$ability) {
            throw "$name score mismatch for $ability"
        }
    }
    if ($spent -ne 27 -or $buy.budget -ne $spent -or $buy.pointsRemaining -ne 0) {
        throw "$name must spend the full 27-point budget."
    }
}

function Test-SergioAdvancement($sheet, $release) {
    $choices = $release.advancement
    if ($sheet.abilityScoreMethod -ne 'Manual/Rolled' -or
            $choices.fighter4Feat -ne 'S-F046' -or $choices.fighter6Feat -ne 'S-F048' -or
            $choices.fighter8Feat -ne 'S-F051' -or $choices.orcIncrease.STR -ne 2 -or
            $choices.orcIncrease.CON -ne 1 -or $choices.slasherIncrease.STR -ne 1) {
        throw 'Sergio roll method, feat order or ability increase mismatch.'
    }
    foreach ($ability in 'STR','DEX','CON','INT','WIS','CHA') {
        $dice = $sheet.rollsByAbility.$ability
        if ($dice.Count -ne 4 -or @($dice | Where-Object { $_ -notin 1..6 }).Count) {
            throw "Expected four d6 for Sergio $ability"
        }
        $roll = $dice | Measure-Object -Sum -Minimum
        $score = $roll.Sum - $roll.Minimum
        if ($score -ne $sheet.baseScores.$ability) { throw "Sergio roll mismatch for $ability" }
        foreach ($increase in $choices.orcIncrease, $choices.slasherIncrease) {
            $entry = $increase.PSObject.Properties[$ability]
            if ($null -ne $entry) { $score += $entry.Value }
        }
        if ($score -ne $sheet.abilities.$ability -or $score -ne $release.abilities.$ability) {
            throw "Sergio score mismatch for $ability"
        }
    }
}

function Test-GideonAdvancement($sheet, $release) {
    $buy = $sheet.pointBuy
    $choices = $release.advancement
    if (!$sheet.proficiencies.skills.Contains('Athletics') -or
            $sheet.abilities.STR -ne 19 -or $release.abilities.STR -ne 16 -or
            $buy.budget -ne 27 -or $buy.pointsRemaining -ne 0 -or
            $choices.variantHumanIncrease.CON -ne 1 -or $choices.variantHumanIncrease.CHA -ne 1 -or
            $choices.heavyArmorMaster.STR -ne 1 -or $choices.paladin8Increase.CHA -ne 2 -or
            $choices.variantHumanFeat -ne 'G-F037' -or $choices.paladin4Feat -ne 'G-F034' -or
            ($release.languages -join ',') -ne 'Common') { throw 'Gideon source or advancement mismatch.' }
    $expected = @{ STR = 15; DEX = 8; CON = 15; INT = 8; WIS = 8; CHA = 15 }
    foreach ($ability in $expected.Keys) {
        $score = $buy.baseScores.$ability
        if ($score -ne $expected[$ability]) { throw "Gideon point buy mismatch for $ability" }
        foreach ($increase in $choices.variantHumanIncrease, $choices.heavyArmorMaster, $choices.paladin8Increase) {
            $entry = $increase.PSObject.Properties[$ability]
            if ($null -ne $entry) { $score += $entry.Value }
        }
        if ($score -ne $release.abilities.$ability) { throw "Gideon release mismatch for $ability" }
    }
    $checks = $release.strengthChecks
    $str = [math]::Floor(($release.abilities.STR - 10) / 2)
    $trained = $str + $sheet.proficiencyBonus
    if ($checks.athletics -ne $trained -or $checks.saveWithoutAura -ne $str -or
            $checks.saveWithOwnAura -ne ($str + 4)) { throw 'Gideon Strength check or save mismatch.' }
    foreach ($id in 'G-A001','G-A002','G-A003','G-A004') {
        $magic = if ($id -eq 'G-A003') { 2 } else { 0 }
        $damage = switch ($id) {
            'G-A003' { "1d8+$($str + $magic + 2)" }
            'G-A004' { [string]($str + 1) }
            default { "1d6+$($str + 2)" }
        }
        if ($checks.attacks.$id.toHit -ne ($trained + $magic) -or $checks.attacks.$id.damage -ne $damage) {
            throw "Gideon attack mismatch for $id"
        }
    }
}

foreach ($character in @('Apateon', 'Gideon', 'Joan', 'Rowan', 'Sergio')) {
    $slug = $character.ToLowerInvariant()
    $prefix = $characters[$character]
    $mappingPath = Join-Path $projectRoot "docs/party-fixtures/$slug-coverage.md"
    $mappingRows = @{}
    $dispositions = @{}
    foreach ($line in Get-Content -LiteralPath $mappingPath) {
        if ($line -notmatch "^\| $prefix-[FAIS]\d{3} \|") { continue }
        $cells = @($line.Trim('|').Split('|') | ForEach-Object { $_.Trim() })
        if ($cells.Count -ne 6 -or @($cells | Where-Object { -not $_ }).Count) {
            throw "Malformed mapping row: $line"
        }
        $id = $cells[0]
        if ($mappingRows.ContainsKey($id)) { throw "Duplicate mapping ID: $id" }
        if ($cells[3] -notin @('Automated', 'Tracked', 'Deferred', 'Unresolved')) {
            throw "Invalid disposition: $id"
        }
        if ($cells[4] -notmatch '[SCIOV]-\d{2}') { throw "Missing parent task: $id" }
        if ($cells[5] -notmatch 'p\.?\s*\d|page\s*\d|PDF') { throw "Missing PDF evidence: $id" }
        $mappingRows[$id] = $cells
        if (-not $dispositions.ContainsKey($cells[3])) { $dispositions[$cells[3]] = 0 }
        $dispositions[$cells[3]]++
        if ($cells[3] -eq 'Deferred') {
            $entryText = $cells[1].Replace([char]0x2019, [char]0x27)
            $matched = @($deferred | Where-Object { $entryText.Contains($_) })
            if ($matched.Count -ne 1) { throw "Non-approved deferred entry: $id $($cells[1])" }
            [void]$seenDeferred.Add($matched[0])
        }
    }
    $inside = $false
    $kind = ''
    $counts = @{ F = 0; A = 0; I = 0; S = 0 }
    foreach ($line in $catalog) {
        if ($line -match '^## (.+)$') { $inside = $Matches[1] -eq $character }
        if (-not $inside) { continue }
        if ($line -eq '### Features and selected options') { $kind = 'F' }
        if ($line -eq '### Attacks and equipment') { $kind = 'A' }
        if ($line.StartsWith('| Item |')) { $kind = 'I'; continue }
        if ($line -eq '### Spell coverage') { $kind = 'S' }
        $isEntry = ($kind -in @('F', 'A') -and $line -match '^- \[[ x]\] ') -or
            ($kind -in @('I', 'S') -and $line.StartsWith('| ') -and
             $line -notmatch '^\| (---|Spell \|)')
        if (-not $isEntry) { continue }
        $counts[$kind]++
        $id = '{0}-{1}{2:000}' -f $prefix, $kind, $counts[$kind]
        if (-not $mappingRows.ContainsKey($id)) { throw "Missing mapping: $id" }
        if (-not $line.Contains("$($mappingRows[$id][3]) [$id](party-fixtures/$slug-coverage.md)")) {
            throw "Missing catalog link or disposition mismatch: $id"
        }
        $name = if ($kind -in @('F', 'A')) {
            ($line.Substring(6) -split ' \(p\.')[0]
        } else { $line.Split('|')[1].Trim() }
        # Feature source labels are preserved in the original catalog.
        $name = ($name -split ' •')[0]
        if (-not $mappingRows[$id][1].StartsWith($name, [StringComparison]::OrdinalIgnoreCase)) {
            throw "Name/order mismatch: $id expected '$name', got '$($mappingRows[$id][1])'"
        }
        if ($kind -in @('I', 'S')) {
            $original = @($line.Trim('|').Split('|') | ForEach-Object { $_.Trim() })
            if ($kind -eq 'I' -and $mappingRows[$id][1] -notmatch "(?:qty|quantity)\s+$($original[1])(?:\D|$)") {
                throw "Missing original quantity: $id"
            }
            if ($kind -eq 'S') {
                $fields = $mappingRows[$id][1] -split ';\s*'
                if ($original[2] -notin $fields -or ($original[1] -notin $fields -and "marker $($original[1])" -notin $fields)) {
                    throw "Missing casting source/marker: $id"
                }
            }
        }
    }
    $count = ($counts.Values | Measure-Object -Sum).Sum
    if ($count -ne $mappingRows.Count) { throw "Extra mapping rows for $character" }
    $fixture = Get-Content -LiteralPath (Join-Path $projectRoot "docs/party-fixtures/$slug.json") -Raw | ConvertFrom-Json
    $release = $fixture.releaseTarget
    Test-PartyProficiencySnapshot $slug $fixture.sourceSnapshot
    Test-PartyProficiencySources $fixture $mappingRows
    $panel = $fixture.sourceSnapshot.attunementReferences
    $duplicates = if ($slug -eq 'rowan') { [pscustomobject]@{} } else { $release.duplicateInventoryRows }
    $priorDuplicates = $duplicateCount
    $priorAttunements = $attunementCount
    $firstItems = @{}
    foreach ($id in ($mappingRows.Keys | Sort-Object)) {
        $row = $mappingRows[$id]
        if (($row[3] -eq 'Unresolved') -ne ($id -eq 'R-F047')) {
            throw "Unexpected unresolved status: $id"
        }
        if ($id -notmatch '-I\d+$') { continue }
        $name = $row[1].Split(';')[0]
        if ($name -match '^(.+) \(attuned\)$') {
            if ($panel.$id -ne $firstItems[$Matches[1]]) { throw "Invalid attunement reference: $id" }
            $attunementCount++
        } elseif ($firstItems.ContainsKey($name) -and $id -ne 'S-I028') {
            if ($duplicates.$id -ne $firstItems[$name] -or !$row[5].Contains("Duplicate of $($duplicates.$id).")) {
                throw "Expected reference to first stack: $id"
            }
            $duplicateCount++
        } else {
            $firstItems[$name] = $id
        }
    }
    if (@($duplicates.PSObject.Properties).Count -ne ($duplicateCount - $priorDuplicates) -or
            @($panel.PSObject.Properties).Count -ne ($attunementCount - $priorAttunements)) {
        throw "Unexpected inventory references for $character"
    }
    # Check the confirmed loadouts against source rows and the displayed AC.
    $gear = $release.startingLoadout
    $equipped = @($gear.armor, $gear.shield, $gear.heldWeapon) | Where-Object { $_ }
    if ($slug -eq 'rowan') {
        $stowed = @($gear.stowedTool)
        $attuned = $gear.attunedFromSheet
        $ac = $release.checksBeforeUnresolvedFeat.armorClass
    } else {
        $stowed = $gear.stowed
        $attuned = $gear.activeAttunements
        $ac = $gear.expectedArmorClass
    }
    $selection = ($equipped -join ',') + '|' + ($stowed -join ',') + '|' + ($attuned -join ',')
    if ($selection -ne $expectedGear[$slug] -or $ac -ne $fixture.sourceSnapshot.armorClass) {
        throw "Starting equipment or AC mismatch: $character"
    }
    foreach ($id in @($equipped) + $attuned) {
        if ($id -notin $firstItems.Values -or $mappingRows[$id][3] -ne 'Automated') {
            throw "Unavailable starting equipment: $id"
        }
    }
    if ($slug -eq 'joan' -and ($fixture.reconciliation.staffHeld -ne $false -or
            $fixture.reconciliation.staffAttunedForRelease -ne $false -or $null -ne $gear.heldWeapon)) {
        throw 'Joan starts with a free hand and an inactive staff.'
    }
    if ($excludedSpells.ContainsKey($slug)) {
        if (($release.exportOnlySpellRows -join ',') -ne ($excludedSpells[$slug] -join ',')) {
            throw "Incorrect export-only spells for $character"
        }
        foreach ($id in $release.exportOnlySpellRows) {
            if ($mappingRows[$id][3] -ne 'Tracked' -or $mappingRows[$id][2] -notmatch 'export history only') {
                throw "Expected spell history only: $id"
            }
        }
    }
    if ($slug -eq 'gideon') {
        Test-GideonAdvancement $fixture.sourceSnapshot $release
        $item = $release.heirloom
        if ($item.itemRow -ne 'G-I012' -or $item.attackRow -ne 'G-A001' -or
                $item.baseItem -ne 'Shortsword' -or $item.displayName -ne $mappingRows[$item.attackRow][1] -or
                $mappingRows[$item.itemRow][1] -ne "$($item.displayName); qty 1") {
            throw 'The heirloom attack must reference one ordinary shortsword.'
        }
    }
    if ($slug -eq 'sergio') {
        Test-SergioAdvancement $fixture.sourceSnapshot $release
        $coins = $fixture.sourceSnapshot.coinPanelPage2
        if (($release.additionalGoldRows -join ',') -ne 'S-I007,S-I028' -or $coins.GP -ne 206 -or
                $release.startingCoins.GP -ne ($coins.GP + $release.additionalGoldRows.Count)) {
            throw 'Sergio starts with 206 GP plus two individual coins.'
        }
        foreach ($id in $release.additionalGoldRows) {
            if ($mappingRows[$id][1] -ne 'Gold; qty 1') { throw "Unexpected Gold row: $id" }
        }
        foreach ($coin in 'CP','SP','EP','PP') {
            if ($release.startingCoins.$coin -ne $coins.$coin) { throw "Unexpected change to $coin" }
        }
    }
    if ($slug -eq 'rowan' -and ($release.hempenRope50ftRows -join ',') -ne 'R-I013,R-I020') {
        throw 'Rowan carries two independent 50-foot hempen ropes.'
    }
    $byDisposition = @('Automated', 'Tracked', 'Deferred', 'Unresolved') | ForEach-Object { [int]$dispositions[$_] }
    $summary = "| [$character](../party-fixtures/$slug-coverage.md) | $($byDisposition -join ' | ') | $count |"
    if ($summary -notin $handoff) { throw "Outdated mapping summary for $character. Expected $summary" }
    for ($i = 0; $i -lt $totals.Count; $i++) { $totals[$i] += $byDisposition[$i] }
    $maps = @($mappingRows.Keys | Where-Object {
        $_ -match '-I\d{3}$' -and $mappingRows[$_][1] -match '^Adventurer.s Map; (qty|quantity) 1$'
    })
    if ($maps.Count -ne 1 -or $mappingRows[$maps[0]][3] -ne 'Automated' -or
            $mappingRows[$maps[0]][4] -notmatch 'C-06-R2') {
        throw "Expected one active Atlas map in $character inventory."
    }
    $mapRows[$slug] = $maps[0]
    if ($slug -eq 'apateon') {
        Test-ApateonAdvancement $fixture.sourceSnapshot $release
        $stealth = $fixture.sourceSnapshot.stealthBonus
        if ($stealth.itemRow -ne 'A-I006' -or $stealth.bonus -ne 1 -or
                $mappingRows[$stealth.itemRow][3] -ne 'Deferred' -or
                $release.stealthWithoutNightstalker -ne ($fixture.sourceSnapshot.skillTotals.Stealth - $stealth.bonus)) {
            throw 'Apateon must lose the deferred Nightstalker Stealth bonus.'
        }
        $history = @($fixture.releaseTarget.historicalInventoryRows | Where-Object { $_.row -eq 'A-I012' })
        if ($history.Count -ne 1 -or $history[0].quantity -ne 0 -or
                $mappingRows['A-I012'][1] -notmatch 'qty 0$' -or $mappingRows['A-I012'][3] -ne 'Tracked') {
            throw 'Apateon A-I012 must remain a historical zero-quantity record.'
        }
    }
    if ($slug -eq 'joan') {
        Test-JoanAdvancement $fixture.sourceSnapshot $release
        $casting = $fixture.sourceSnapshot.spellcasting
        $levels = $casting.wizardLeveledRowsByLevel
        $leveled = @($levels.'1') + @($levels.'2') + @($levels.'3')
        $book = @($fixture.releaseTarget.startingWizardBook.rows)
        $wizard = @($mappingRows.Keys | Where-Object { $mappingRows[$_][1] -match '; Wizard; marker ' })
        $domain = @($mappingRows.Keys | Where-Object { $mappingRows[$_][1] -match '; Cleric \(Always Prepared\); marker P$' })
        if ($book.Count -ne 11 -or @($book | Sort-Object -Unique).Count -ne 11 -or
                (Compare-Object $book $leveled) -or
                (Compare-Object $wizard ($book + $casting.wizardCantripRows)) -or
                (Compare-Object $domain $casting.clericDomainRows)) {
            throw 'Joan casting sources disagree with the confirmed starting book or domain grants.'
        }
        foreach ($id in $book) {
            if ($mappingRows[$id][1] -notmatch '; Wizard; marker ' -or $id -in $casting.wizardCantripRows) {
                throw "Unexpected starting book entry: $id"
            }
        }
    }
    if ($slug -eq 'rowan') {
        $atlas = $fixture.releaseTarget.startingAtlas
        if ($atlas.sourceRow -ne 'R-F016' -or $mappingRows[$atlas.sourceRow][1] -notmatch 'Adventurer.s Atlas') {
            throw 'Missing Cartographer Atlas source.'
        }
        $snapshot = $fixture.sourceSnapshot
        $target = $fixture.releaseTarget
        $plans = $target.replicateMagicItem.plans
        $created = @($plans | Where-Object { $_.createdItem })
        if (@($plans.row | Sort-Object -Unique).Count -ne 5 -or $plans.Count -ne 5 -or
                $created.Count -ne 3 -or @($created.createdItem | Sort-Object -Unique).Count -ne 3) {
            throw 'Rowan needs five distinct plans and three separate created item references.'
        }
        foreach ($plan in $plans) {
            $planName = ($mappingRows[$plan.row][1] -split ' •')[0]
            if ($plan.createdItem -and $planName -ne ($mappingRows[$plan.createdItem][1] -split ';')[0]) {
                throw "Created item disagrees with plan $($plan.row)"
            }
        }
        foreach ($ability in 'STR','DEX','CON','INT','WIS','CHA') {
            $score = $snapshot.baseScores.$ability
            foreach ($increase in $snapshot.increasesByRow.PSObject.Properties) {
                $bonus = $increase.Value.PSObject.Properties[$ability]
                if ($null -ne $bonus) { $score += $bonus.Value }
            }
            if ($score -ne $snapshot.abilities.$ability) { throw "Rowan export mismatch for $ability" }
        }
        $feat = $target.martialWeaponTraining
        if ($mappingRows[$feat.row][3] -eq 'Unresolved' -and
                ($null -ne $feat.replacement -or $null -ne $feat.tridentProficiency -or $null -ne $feat.releaseDexterity)) {
            throw 'An unresolved feat cannot establish final Dexterity or trident proficiency.'
        }
    }
    $expectedStatus = if ($dispositions.ContainsKey('Unresolved')) { 'RecordedWithUnresolvedEntries' } else { 'Recorded' }
    if ($fixture.coverageCatalog.catalogMappingStatus -ne $expectedStatus -or
            $fixture.coverageCatalog.mappingDocument -ne "docs/party-fixtures/$slug-coverage.md" -or
            $fixture.releaseTarget.totalLevel -ne 9) {
        throw "Unexpected fixture mapping status, path or release level: $character"
    }
    foreach ($pair in @(@('pdf', 'sha256'), @('olderProjectPdf', 'olderProjectPdfSha256'),
            @('olderProjectTemplate', 'olderProjectTemplateSha256'), @('scoreCalculations', 'scoreCalculationsSha256'))) {
        $pathProperty = $fixture.source.PSObject.Properties[$pair[0]]
        if ($null -eq $pathProperty -or -not $pathProperty.Value) { continue }
        $hash = (Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path $projectRoot $pathProperty.Value)).Hash
        if ($hash -ne $fixture.source.($pair[1])) { throw "Source hash changed: $($pathProperty.Value)" }
    }
    $total += $count
    [pscustomobject]@{ Character = $character; Entries = $count; Features = $counts.F;
        Attacks = $counts.A; Items = $counts.I; Spells = $counts.S; Dispositions = $dispositions }
}
if ($duplicateCount -ne 21 -or $attunementCount -ne 10) { throw 'Inventory reference count changed.' }
if ($seenDeferred.Count -ne 9) { throw 'The nine deferred homebrew effects were not all mapped.' }
$summary = "| Total | $($totals -join ' | ') | $total |"
if ($summary -notin $handoff) { throw "Outdated party totals. Expected $summary" }
$holders = @($atlas.carriedMapRowsByCharacter.PSObject.Properties)
if ($holders.Count -ne $characters.Count -or @($holders.Value | Sort-Object -Unique).Count -ne $characters.Count) {
    throw 'The starting Atlas requires five distinct carried maps.'
}
foreach ($holder in $holders) {
    if (-not $mapRows.ContainsKey($holder.Name) -or $mapRows[$holder.Name] -ne $holder.Value) {
        throw "Atlas assignment does not match inventory for $($holder.Name)."
    }
}
$documents = @('docs/PARTY_FEATURE_COVERAGE.md', 'docs/ACTIVE_TASK.md', 'docs/party-fixtures/README.md',
    'docs/tasks/2026-12-15-s01a-source-mapping.md', 'docs/tasks/2026-12-16-s01a-checkpoint.md', 'docs/ROADMAP.md', 'docs/FIRST_PLAYABLE.md',
    'docs/PARTY_ROSTER.md', 'docs/PROJECT_HEALTH.md', 'docs/IMPLEMENTATION_PLAN.md') +
    @($characters.Keys | ForEach-Object { "docs/party-fixtures/$($_.ToLowerInvariant())-coverage.md" })
$localLinks = 0
foreach ($relative in $documents) {
    $path = Join-Path $projectRoot $relative
    $content = Get-Content -LiteralPath $path -Raw
    foreach ($match in [regex]::Matches($content, '\]\(([^)]+)\)')) {
        $target = $match.Groups[1].Value
        if ($target -match '^[a-z]+://|^#') { continue }
        $target = ($target -split '#')[0]
        if (-not (Test-Path -LiteralPath (Join-Path (Split-Path -Parent $path) $target))) {
            throw "Broken local link in ${relative}: $target"
        }
        $localLinks++
    }
}
Write-Output "PASS: $total entries; five fixtures and retained source hashes; $duplicateCount duplicates and $attunementCount attunement references; exactly nine named deferred effects; $localLinks local file links. Documentation integrity only (link anchors and external sites not checked)."
