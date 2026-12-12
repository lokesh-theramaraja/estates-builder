function Test-DeliveryPayload {
    param([Parameter(Mandatory)][string]$Path)
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { throw "Payload not found" }
    $item = Get-Item -LiteralPath $Path
    if ($item.Length -eq 0) { throw "Empty payload rejected" }
    Get-FileHash -LiteralPath $Path -Algorithm SHA256
}
