$map=@{}
cat .\input.txt | %{$firstSpace=$_.IndexOf(" ");$map[$_.Substring(0, $firstSpace)] = $_.Substring($firstSpace + 1).Split(" ")}
function p($s) {return [int]::Parse($s)}
function v($x,$y) {return [pscustomobject] @{x=$x;y=$y}}
function G($key)
{
    Write-Debug "IN: $key"
    $vals = $map[$key]
    switch($vals[1]) {
        "between" {$p1=G $vals[2];$p2=G $vals[4];$out=v (($p1.x + $p2.x)/2) (($p1.y + $p2.y)/2)}
        "at" {$parts=$vals[2].Split(",");$out=v (p $parts[0]) (p $parts[1])}
        default {$p1=G $vals[3];$parts=$vals[1].Split(",");$p2=v (p $parts[0]) (p $parts[1]);$out=v ($p1.x + $p2.x) ($p1.y + $p2.y)}
    }
    Write-Debug "OUT: ($($out.x),$($out.y))"
    return $out
}
$r=G "SHOVEL"
"$($r.x),$($r.y)"