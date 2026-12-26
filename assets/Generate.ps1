$ErrorActionPreference = "Stop"
Add-Type -AssemblyName PresentationCore,PresentationFramework,WindowsBase
Set-Location $PSScriptRoot
function Write-RitmoIcon([int]$size,[string]$path) {
    $visual = New-Object Windows.Media.DrawingVisual
    $context = $visual.RenderOpen()
    $scale = $size / 40
    $context.PushTransform([Windows.Media.ScaleTransform]::new($scale,$scale))
    $green = [Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString('#63E6B5'))
    $ink = [Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString('#102C28'))
    $context.DrawRoundedRectangle($ink,$null,[Windows.Rect]::new(0,0,40,40),10,10)
    $context.PushTransform([Windows.Media.TranslateTransform]::new(4,5))
    $context.DrawGeometry($green,$null,[Windows.Media.Geometry]::Parse('M1,21 L6,8 Q7,6 9,6 H15 L8,24 Q7,26 5,26 H2 Q0,26 1,21 Z M12,26 L20,5 Q21,3 23,3 H29 L21,24 Q20,26 18,26 Z'))
    $context.DrawEllipse($green,$null,[Windows.Point]::new(28,23),3,3)
    $context.Pop()
    $context.Pop()
    $context.Close()
    $bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new($size,$size,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $encoder = [Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $stream = [IO.File]::Create($path)
    try {$encoder.Save($stream)} finally {$stream.Dispose()}
}
foreach($size in 44,50,150,256) { Write-RitmoIcon $size "$PSScriptRoot\Logo$size.png" }
$bytes = [IO.File]::ReadAllBytes("$PSScriptRoot\Logo256.png")
$writer = [IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\Ritmo.ico"))
try {
    $writer.Write([byte[]](0,0,1,0,1,0,0,0,0,0,1,0,32,0))
    $writer.Write([int]$bytes.Length)
    $writer.Write([int]22)
    $writer.Write($bytes)
} finally {$writer.Dispose()}
