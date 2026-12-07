$map=@{}
cat .\input.txt | %{
    $firstSpace=$_.IndexOf(" ");
    $map[$_.Substring(0, $firstSpace)] += $_.Substring($firstSpace + 1)}
function p($s) {return [int]::Parse($s)}
function v($x,$y) {return [pscustomobject] @{x=$x;y=$y}}
$badKeys = @()
function G($key)
{
    if ($badKeys -contains $key)
    {
        Write-Debug "BAD: $key"
        return
    }
    Write-Debug "IN: $key"
    $allVals = $map[$key]
    if ($allVals -is [string])
    {
        return GVal $allVals
    }
    for ($i = 0; $i -lt $allVals.Length; $i++)
    {
        $poss = GVal $allVals[$i]
        if ($poss) {return $poss}
    }
    $badKeys += $key
    Write-Debug "BAD FOUND: $key"
    return
}
function GVal($valsString)
{
    $out = $null
    $vals = $valsString.Split(" ")
    switch($vals[1]) {
        "between" {$p1=G $vals[2];$p2=G $vals[4];if ($p1 -and $p2) { $out=v (($p1.x + $p2.x)/2) (($p1.y + $p2.y)/2)}}
        "at" {$parts=$vals[2].Split(",");$out=v (p $parts[0]) (p $parts[1])}
        default {$p1=G $vals[3];if ($p1) {$parts=$vals[1].Split(",");$p2=v (p $parts[0]) (p $parts[1]);$out=v ($p1.x + $p2.x) ($p1.y + $p2.y)}}
    }
    if (-not $out) {return}
    Write-Debug "OUT: ($($out.x),$($out.y))"
    return $out
}
$HSGQ=G "HSGQ"
$JKNT = G "JKNT"
$SCPTNS = p ($HSGQ.x + $JKNT.x)/2 ($HSGQ.y + $JKNT.y)/2
$d = p ($SCPTNS.x - $HSGQ.x) ($SCPTNS.y - $HSGQ.y)
$r = p ($HSGQ.x + 2*$d.x) ($HSGQ.y + 2*$d.y)
"$($r.x),$($r.y)"