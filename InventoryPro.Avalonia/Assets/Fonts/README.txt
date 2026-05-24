This folder is intended to hold Inter font files for InventoryPro.Avalonia.

Please add the font file named exactly:
  Inter-Regular.ttf

Recommended steps:
1) Drop the Inter-Regular.ttf file into this folder.
2) Confirm InventoryPro.Avalonia.csproj contains:
   <ItemGroup>
	 <AvaloniaResource Include="Assets/Fonts/Inter-Regular.ttf" />
   </ItemGroup>
   (This file already contains that entry.)
3) Update Assets/Themes.axaml to reference the embedded font when ready:
   <FontFamily x:Key="InterFont">avares://InventoryPro.Avalonia/Assets/Fonts/Inter-Regular.ttf#Inter</FontFamily>
   Ensure the part after '#' matches the internal font family name inside the TTF (commonly "Inter").

If you provide the TTF file here, I can add it to the project for you.