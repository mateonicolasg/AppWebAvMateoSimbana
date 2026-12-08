$ErrorActionPreference = 'Stop'
$target = 'C:\Users\mateo\Source\Repos\Simbaña.Mateo.Ex1'
$backup = Join-Path $target ('RespaldoInicial-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $backup | Out-Null
$projects = 'EntityLayer.Inventario','DAL.Inventario','BLL.Inventario','WebAppInventario'
foreach ($name in $projects) {
    $projectDir = Join-Path $target $name
    $backupDir = Join-Path $backup $name
    New-Item -ItemType Directory -Path $backupDir | Out-Null
    Get-ChildItem -LiteralPath $projectDir -File | Copy-Item -Destination $backupDir
    Copy-Item -Path (Join-Path $PSScriptRoot "$name\*") -Destination $projectDir -Recurse -Force
}
Copy-Item -LiteralPath (Join-Path $target 'Simbaña.Mateo.Ex1.slnx') -Destination $backup
foreach ($name in $projects) {
    $path = Join-Path $target "$name\$name.csproj"
    [xml]$xml = Get-Content -LiteralPath $path
    $ns = $xml.DocumentElement.NamespaceURI
    function Add-Node($parent, $name, $attrs) {
        $node = $xml.CreateElement($name, $ns)
        foreach ($key in $attrs.Keys) { $node.SetAttribute($key, $attrs[$key]) }
        [void]$parent.AppendChild($node)
        return $node
    }
    foreach ($node in $xml.SelectNodes('//*[local-name()="Compile"]')) {
        if ($node.Include -eq 'Class1.cs') { $node.SetAttribute('Include','Producto.cs') }
    }
    $group = Add-Node $xml.DocumentElement 'ItemGroup' @{}
    $refs = @()
    if ($name -eq 'DAL.Inventario') {
        $refs = @('EntityLayer.Inventario')
        [void](Add-Node $group 'Reference' @{Include='System.Configuration'})
    }
    if ($name -eq 'BLL.Inventario') { $refs = @('EntityLayer.Inventario','DAL.Inventario') }
    if ($name -eq 'WebAppInventario') {
        $refs = @('EntityLayer.Inventario','BLL.Inventario')
        [void](Add-Node $group 'Content' @{Include='Default.aspx'})
        [void](Add-Node $group 'Content' @{Include='Content\inventario.css'})
        $code = Add-Node $group 'Compile' @{Include='Default.aspx.cs'}
        $dependent = Add-Node $code 'DependentUpon' @{}
        $dependent.InnerText = 'Default.aspx'
        $designer = Add-Node $group 'Compile' @{Include='Default.aspx.designer.cs'}
        $dependent = Add-Node $designer 'DependentUpon' @{}
        $dependent.InnerText = 'Default.aspx'
        $webProp = $xml.Project.PropertyGroup[0]
        $webProp.UseIISExpress = 'true'
        $xml.SelectSingleNode('//*[local-name()="UseIIS"]').InnerText = 'True'
        $xml.SelectSingleNode('//*[local-name()="IISUrl"]').InnerText = 'http://localhost:50721/'
        [void](Add-Node $webProp 'IISExpressUseClassicPipelineMode' @{})
        $xml.SelectSingleNode('//*[local-name()="IISExpressUseClassicPipelineMode"]').InnerText = 'true'
    }
    foreach ($ref in $refs) {
        $node = Add-Node $group 'ProjectReference' @{Include="..\$ref\$ref.csproj"}
        [xml]$other = Get-Content -LiteralPath (Join-Path $target "$ref\$ref.csproj")
        $guid = Add-Node $node 'Project' @{}
        $guid.InnerText = $other.Project.PropertyGroup[0].ProjectGuid
        $label = Add-Node $node 'Name' @{}
        $label.InnerText = $ref
    }
    $xml.Save($path)
}
$solution = @'
<Solution>
  <Project Path="EntityLayer.Inventario/EntityLayer.Inventario.csproj" />
  <Project Path="DAL.Inventario/DAL.Inventario.csproj" />
  <Project Path="BLL.Inventario/BLL.Inventario.csproj" />
  <Project Path="WebAppInventario/WebAppInventario.csproj" />
</Solution>
'@
[IO.File]::WriteAllText((Join-Path $target 'Simbaña.Mateo.Ex1.slnx'), $solution, [Text.UTF8Encoding]::new($false))
Write-Output "Implementación instalada. Respaldo: $backup"
