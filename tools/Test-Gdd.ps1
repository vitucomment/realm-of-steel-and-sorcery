# Executar com PowerShell a partir de qualquer pasta. Somente leitura.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
function Read-ProjectText($relative) {
    [IO.File]::ReadAllText((Join-Path $root $relative))
}
function Assert-Design($ok,$case) { if (!$ok) { throw "Falha em $case" } }
$index = Read-ProjectText 'design/gdd/systems-index.md'
$ids = [regex]::Matches($index,'(?m)^\| (\d+) \| [^\r\n]+?\| MVP \| [^|]+ \| \[[^\]]+\]\(([^)]+\.md)\)')
Assert-Design ($ids.Count -eq 22) 'quantidade do MVP'
$docs = @{}
foreach($id in $ids) {
    $file=$id.Groups[2].Value
    $body=Read-ProjectText "design/gdd/$file"
    $docs[$id.Groups[1].Value]=$body
    foreach($pattern in 'Overview','Player Fantasy','Detailed (Design|Rules)','Formulas','Edge Cases','Dependencies','Tuning Knobs','Acceptance Criteria'){
        Assert-Design ($body -match "(?m)^## ($pattern)") "$file / $pattern"
    }
    $criteria=($body -split '## Acceptance Criteria',2)[1] -split '(?m)^## ' | Select-Object -First 1
    Assert-Design ($criteria -match '(?m)^1\. ') "$file / casos"
}
Assert-Design ($docs.Count -eq 22) 'IDs únicos'
$registry=Read-ProjectText 'design/registry/entities.yaml'
$entries=[regex]::Matches($registry,'(?ms)^  - name: (\w+).*?(?=^  - name:|^\S|\z)')
$values=@{}
foreach($entry in $entries){
    $name=$entry.Groups[1].Value
    Assert-Design ($entry.Value -match '(?m)^    source: (design/gdd/[^\s]+)') $name
    $source=Read-ProjectText $Matches[1]
    if($entry.Value -match '(?m)^    value: ([0-9.]+)'){
        $values[$name]=[double]$Matches[1]
        $number=[regex]::Escape(($Matches[1] -replace '\.0$','')) -replace '\\\.','[.,]'
        $percent=[math]::Round(100*$values[$name],6)
        if($source -notmatch "(?<!\d)$number(?!\d)|$percent\s*%"){Write-Warning "Verificar representação de $name"}
    }
}
foreach($ref in [regex]::Matches($registry,'(?m)^      - (design/gdd/[^\s]+)')){
    Assert-Design (Test-Path (Join-Path $root $ref.Groups[1].Value)) $ref.Value
}
# Exemplos de referência. Não executam o motor.
$floorHP=1+[math]::Floor($values.vida_max_capitao*$values.limiar_fase2_capitao)
Assert-Design ($floorHP -eq 401 -and $docs['21'].Contains('401') -and $docs['15'].Contains('401')) 'fase do Capitão'
Assert-Design ($docs['13'].Contains('guarda_ativa_no_início_dos_contatos') -and $docs['5'].Contains('soltura de guarda')) 'fim de bloqueio'
foreach($id in '12','20','21'){Assert-Design ($docs[$id].Contains('acao_prevista')) "padrão $id"}
Assert-Design ([math]::Ceiling($values.postura_max_guerreiro_mvp/30) -eq 5) 'bloqueios'
Assert-Design ([math]::Abs(30*1.08*$values.mult_parry-81) -lt 0.001) 'parry'
Assert-Design ([math]::Round(8*1.12) -eq 9) 'desarmado'
Assert-Design (72*[math]::Exp(-0.25/0.06) -le 2) 'barra de vida'
foreach($hz in 30,60){
    $x=0.0
    $decay=[math]::Exp(-1/($hz*0.15))
    for($i=0;$i -lt $hz/2;$i++){ $x+=4*[math]::Pow($decay,$i)*0.15*(1-$decay) }
    Assert-Design ([math]::Abs($x-0.5786) -lt 0.0001) "recuo $hz"
}
"OK: $($docs.Count) GDDs, $($values.Count) constantes, $($entries.Count) entradas, exemplos de referência."
