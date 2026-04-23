
Imports System.Runtime.InteropServices
Imports System.Text

Public Class WebServer
    Public Shared Function GetDashboardHtml() As String
        Dim sb As New Text.StringBuilder()

        sb.AppendLine("<!DOCTYPE html>")
        sb.AppendLine("<html lang='en'>")
        sb.AppendLine("<head>")
        sb.AppendLine("<meta charset='UTF-8'>")
        sb.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1.0'>")
        sb.AppendLine("<title>ESA-Y</title>")

        ' === CSS ===
        sb.AppendLine("<style>")
        sb.AppendLine(":root {")
        sb.AppendLine("  --accent-dark: #8FB91E;")
        ' sb.AppendLine("  --accent: #B2E425;")  ' your green
        sb.AppendLine("}")

        sb.AppendLine("body { margin:0; font-family:Segoe UI, Arial, sans-serif; background:#0f1014; color:#e6e6e6; height:100vh; display:flex; flex-direction:column; }")
        sb.AppendLine(".acu-header { height:52px; background:#151720; border-bottom:1px solid #2b2e3a; display:flex; align-items:center; padding:0 16px; justify-content:space-between; }")

        sb.AppendLine(".acu-header-left { display:flex; flex-direction:column; }")

        sb.AppendLine("    .acu-title{font-size:20px;font-weight:600;color:#FFFFFF;}")  '#FFFFFF = white, #8FB91E; = green
        sb.AppendLine("    .acu-subtitle{font-size:8px;color:#FFFFFF;}") ' color was #9aa3c0;
        '==================/CENTER/+++++++++++++++++++++++++
        sb.AppendLine(".acu-header-center { height:52px; background:#151720; border-bottom:1px solid #2b2e3a; display:flex; align-items:center; padding:0 16px; justify-content:space-between; }")

        '  sb.AppendLine("    .acu-center-title{font-size:16px;font-weight:600;color:#8FB91E;}")
        ' sb.AppendLine("    .acu-center-subtitle{font-size:8px;color:#9aa3c0;}")

        sb.AppendLine(".acu-header-center {")
        sb.AppendLine("  display:flex;")
        sb.AppendLine("  flex-direction:column;")
        sb.AppendLine("  justify-content:center;")
        sb.AppendLine("  align-items:center;")
        sb.AppendLine("}")

        sb.AppendLine(".acu-center-title {")
        sb.AppendLine("  font-size:22px;")
        sb.AppendLine("  font-weight:600;")
        sb.AppendLine("  color:#8FB91E;") '#cfd6f5;")
        sb.AppendLine("  letter-spacing:1px;")
        sb.AppendLine("}")

        sb.AppendLine(".acu-center-subtitle {")
        sb.AppendLine("  font-size:9px;")
        sb.AppendLine("  color:#7f8bb3;")
        sb.AppendLine("  margin-top:2px;")
        sb.AppendLine("  letter-spacing:0.5px;")
        sb.AppendLine("}")





        sb.AppendLine(".acu-header-right { display:flex; align-items:center; gap:16px; font-size:11px; }")
        sb.AppendLine(".acu-pill { padding:4px 10px; border-radius:999px; border:1px solid #2f3545; background:#181b26; color:#cfd6f5; }")
        sb.AppendLine(".acu-pill.ok { border-color:#1fbf75; color:#bfffe0; }")
        sb.AppendLine(".acu-pill.warn { border-color:#ffcc33; color:#ffe9a8; }")


        sb.AppendLine(".acu-layout {")
        sb.AppendLine("  flex:1;")
        sb.AppendLine("  display:grid;")
        sb.AppendLine("  grid-template-columns:260px minmax(0,1.6fr) 320px;")
        sb.AppendLine("  gap:10px;")
        sb.AppendLine("  padding:10px;")
        sb.AppendLine("  box-sizing:border-box;")
        sb.AppendLine("  min-height:0;")   ' ⭐ CRITICAL — allows center panel to shrink
        sb.AppendLine("}")


        sb.AppendLine(".panel {")
        sb.AppendLine("  background:#151720;")
        sb.AppendLine("  border:1px solid #2b2e3a;")
        sb.AppendLine("  border-radius:6px;")
        sb.AppendLine("  padding:10px;")
        sb.AppendLine("  box-sizing:border-box;")
        sb.AppendLine("  display:flex;")        ' ⭐ allows shrinking
        sb.AppendLine("  flex-direction:column;")
        sb.AppendLine("  min-height:0;")       ' ⭐ CRITICAL for scrollbars
        sb.AppendLine("}")

        '   sb.AppendLine(".center-title {")
        ' sb.AppendLine("  text-align:center;")
        ' sb.AppendLine("  font-size:22px;")
        ' sb.AppendLine("  font-weight:600;")
        ' sb.AppendLine("  color:#e0e0e0;")
        ' sb.AppendLine("  margin:10px 0 6px 0;")
        ' sb.AppendLine("  letter-spacing:1px;")
        ' sb.AppendLine("}")



        sb.AppendLine(".panel-title{font-size: 12px;font-weight:600;color:#8FB91E;margin-bottom:6px;text-transform:uppercase;}")
        sb.AppendLine(".section { margin-bottom:10px; }")
        sb.AppendLine(".field-row { display:flex; justify-content:space-between; align-items:center; font-size:11px; margin:2px 0; }")
        sb.AppendLine(".field-label { color:#9aa3c0; }")
        sb.AppendLine(".field-value { color:#5ecbff; padding:2px 6px; border-radius:4px; background:#1a1d28; min-width:60px; text-align:right; }")

        ' ⭐ TABLES: LAYOUT + SCROLL

        sb.AppendLine(".table-container {")
        sb.AppendLine("  height:50%;")              ' ⭐ force equal height
        sb.AppendLine("  display:flex;")
        sb.AppendLine("  flex-direction:column;")
        sb.AppendLine("  min-height:0;")
        sb.AppendLine("}")




        ' Optional header label above each table
        sb.AppendLine(".table-header { font-size:13px; font-weight:600; color:#8FB91E; margin-bottom:4px; }")

        sb.AppendLine(".table-wrapper {")
        sb.AppendLine("  flex:1;")
        sb.AppendLine("  min-height:0;")
        sb.AppendLine("  overflow-y:auto;")   ' ⭐ scroll here
        sb.AppendLine("  overflow-x:hidden;")
        sb.AppendLine("  border:1px solid #2b2e3a;")
        sb.AppendLine("  border-radius:4px;")
        sb.AppendLine("  background:#151720;")
        sb.AppendLine("  display:flex;")
        sb.AppendLine("  flex-direction:column;")
        sb.AppendLine("}")

        ' Table core
        sb.AppendLine("table {")
        sb.AppendLine("  width:100%;")
        sb.AppendLine("  border-collapse:collapse;")
        sb.AppendLine("  font-size:11px;")
        sb.AppendLine("  table-layout:fixed;")   ' keeps headers aligned with cells
        sb.AppendLine("}")

        ' Header cells (sticky)
        sb.AppendLine("thead { background:#1b1f2b; position:sticky; top:0; z-index:1; }")
        sb.AppendLine("th { color:#9aa3c0; font-weight:500; text-align:left; padding:4px 6px; border-bottom:1px solid #222636; }")

        ' Body cells
        sb.AppendLine("td { padding:4px 6px; border-bottom:1px solid #222636; white-space:nowrap; }")

        ' Alternating rows + selected row
        sb.AppendLine("tbody tr:nth-child(even) { background:#171a24; }")
        sb.AppendLine("tbody tr.selected { background:#253047; }")


        sb.AppendLine(".right-grid { display:grid; grid-template-columns:1fr 1fr; gap:6px; margin-top:8px; }")

        'BUTTONS NIK

        sb.AppendLine(".right-grid { display:grid; grid-template-columns:1fr 1fr; gap:6px; margin-top:8px; }")
        sb.AppendLine(".btn { font-size:11px; padding:6px 8px; border-radius:4px; border:1px solid #2f3545; background:#1a1d28; color:#e6e6e6; cursor:pointer; }")
        sb.AppendLine(".btn:hover { background:#222636; }")
        sb.AppendLine(".btn-primary:hover { background:var(--accent-dark); }")
        sb.AppendLine(".btn-danger { border-color:#ffcc33; color:#ffcc33; }")
        sb.AppendLine(".input-small { width:70px; padding:3px 4px; border-radius:4px; border:1px solid #2b2e3a; background:#10121a; color:#e6e6e6; font-size:11px; box-sizing:border-box; }")
        sb.AppendLine(".field-value { color:var(--accent); padding:2px 6px; border-radius:4px; background:#1a1d28; min-width:60px; text-align:right; }")

        ' ⭐ UNIFORM ROW HEIGHT (smaller + identical)
        sb.AppendLine("tbody td {")
        sb.AppendLine("  padding:2px 4px;")   ' smaller padding
        sb.AppendLine("  height:18px;")       ' fixed row height
        sb.AppendLine("}")

        sb.AppendLine("thead th {")
        sb.AppendLine("  padding:2px 4px;")   ' match header height
        sb.AppendLine("  height:18px;")
        sb.AppendLine("}")
        ' ⭐ PASTE THESE AT THE END OF <style>:

        sb.AppendLine(".center-tables {")
        sb.AppendLine("  flex:1;")
        sb.AppendLine("  min-height:0;")
        sb.AppendLine("  display:flex;")
        sb.AppendLine("  flex-direction:column;")
        sb.AppendLine("}")

        sb.AppendLine(".library-table {")
        sb.AppendLine("  height:60%;")   ' change to 40% or 50% if you want
        sb.AppendLine("  min-height:0;")
        sb.AppendLine("}")

        sb.AppendLine(".visible-table {")
        sb.AppendLine("  height:40%;")   ' change to 60% or 50% if you want
        sb.AppendLine("  min-height:0;")
        sb.AppendLine("}")

        sb.AppendLine("</style>")
        sb.AppendLine("</head>")
        sb.AppendLine("<body>")

        ' === HEADER ===
        sb.AppendLine("<div class='acu-header'>")

        ' LEFT
        sb.AppendLine("  <div class='acu-header-left'>")
        sb.AppendLine("    <div class='acu-title'>ESA-Y</div>")
        sb.AppendLine("    <div class='acu-subtitle'>MAKING SATELLITE EASY</div>")
        sb.AppendLine("  </div>")

        ' CENTER (NEW)
        sb.AppendLine("  <div class='acu-header-center'>")
        sb.AppendLine("    <div class='acu-center-title'>Antenna Control Unit</div>")
        sb.AppendLine("    <div class='acu-center-subtitle'>03.04.2026 V.46 HTTP</div>")
        sb.AppendLine("  </div>")

        ' RIGHT
        sb.AppendLine("  <div class='acu-header-right'>")
        sb.AppendLine("    <div class='acu-pill'>UTC: <span id='utcClock'>--:--:--</span></div>")
        sb.AppendLine("    <div class='acu-pill'>Selected: <span id='selectedName'>None</span></div>")
        sb.AppendLine("    <div class='acu-pill'>Next: <span id='nextName'></span></div>")
        sb.AppendLine("  </div>")

        sb.AppendLine("</div>")


        sb.AppendLine("<div class='acu-layout'>")

        ' === LEFT PANEL ===
        sb.AppendLine("<div class='panel'>")

        ' CONNECTIONS
        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>Connections</div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>SMLC</div><div class='field-value' id='conn_smlc'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Modem</div><div class='field-value' id='conn_modem'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>GPS</div><div class='field-value' id='conn_gps'>---</div></div>")
        sb.AppendLine("  </div>")

        ' SYSTEM STATUS
        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>System Status</div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>X Position</div><div class='field-value' id='sys_xpos'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>X Error</div><div class='field-value' id='sys_xerr'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Y Position</div><div class='field-value' id='sys_ypos'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Y Error</div><div class='field-value' id='sys_yerr'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>X Velocity</div><div class='field-value' id='sys_xvel'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Y Velocity</div><div class='field-value' id='sys_yvel'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Active Mode</div><div class='field-value' id='sys_mode'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>System Status</div><div class='field-value' id='sys_status'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>System Error</div><div class='field-value' id='sys_error'>---</div></div>")
        sb.AppendLine("  </div>")

        ' ACU COMMAND
        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>ACU Command</div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Az CmdPos</div><div class='field-value' id='cmd_azpos'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>El CmdPos</div><div class='field-value' id='cmd_elpos'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>X CmdPos</div><div class='field-value' id='cmd_xpos'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>X Velocity</div><div class='field-value' id='cmd_xvel'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Y CmdPos</div><div class='field-value' id='cmd_ypos'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Y Velocity</div><div class='field-value' id='cmd_yvel'>---</div></div>")



        sb.AppendLine("  </div>")

        ' LOCATION
        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>Location</div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Lon</div><div class='field-value' id='loc_lon'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Lat</div><div class='field-value' id='loc_lat'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Alt</div><div class='field-value' id='loc_alt'>---</div></div>")
        sb.AppendLine("  </div>")

        ' OFFSETS
        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>Offsets</div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Yaw</div><div class='field-value' id='off_yaw'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Pitch</div><div class='field-value' id='off_pitch'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Roll</div><div class='field-value' id='off_roll'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Az Offset</div><div class='field-value' id='off_az'>---</div></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>El Offset</div><div class='field-value' id='off_el'>---</div></div>")
        sb.AppendLine("  </div>")

        sb.AppendLine("</div>") ' END LEFT PANEL

        ' === CENTER PANEL ===
        sb.AppendLine("<div class='panel'>")

        '  sb.AppendLine("<div class='center-title'>ANTENNA CONTROL UNIT</div>")


        ' ⭐ WRAPPER THAT CONTROLS THE HEIGHT SPLIT
        sb.AppendLine("  <div class='center-tables'>")




        ' ============================
        ' SATELLITE LIBRARY (TOP)
        ' ============================
        sb.AppendLine("    <div class='table-container library-table'>")
        sb.AppendLine("      <div class='table-header'>SATELLITE LIBRARY</div>")
        sb.AppendLine("      <div class='table-wrapper'>")
        sb.AppendLine("        <table>")
        sb.AppendLine("          <thead>")
        sb.AppendLine("            <tr>")
        sb.AppendLine("              <th style='width:120px'>Name</th>")
        sb.AppendLine("              <th style='width:50px'>NORAD</th>")
        sb.AppendLine("              <th style='width:180px'>AOS</th>")
        sb.AppendLine("              <th style='width:180px'>LOS</th>")
        sb.AppendLine("              <th style='width:90px'>Until AOS</th>")
        sb.AppendLine("              <th style='width:60px'>El Crnt</th>")
        sb.AppendLine("              <th style='width:60px'>El Max</th>")
        sb.AppendLine("            </tr>")
        sb.AppendLine("          </thead>")
        sb.AppendLine("          <tbody id='satLibraryBody'></tbody>")
        sb.AppendLine("        </table>")
        sb.AppendLine("      </div>")
        sb.AppendLine("    </div>")

        ' ============================
        ' VISIBLE SATELLITES (BOTTOM)
        ' ============================
        sb.AppendLine("    <div class='table-container visible-table'>")
        sb.AppendLine("      <div class='table-header'>VISIBLE SATELLITES</div>")
        sb.AppendLine("      <div class='table-wrapper'>")
        sb.AppendLine("        <table>")
        sb.AppendLine("          <thead>")
        sb.AppendLine("            <tr>")
        sb.AppendLine("              <th style='width:120px'>Name</th>")
        sb.AppendLine("              <th style='width:55px'>NORAD</th>")
        sb.AppendLine("              <th style='width:180px'>AOS</th>")
        sb.AppendLine("              <th style='width:180px'>LOS</th>")
        sb.AppendLine("              <th style='width:90px'>Until LOS</th>")
        sb.AppendLine("              <th style='width:60px'>El Crnt</th>")
        sb.AppendLine("              <th style='width:60px'>El Max</th>")
        sb.AppendLine("              <th style='width:70px'>Select</th>")
        sb.AppendLine("            </tr>")
        sb.AppendLine("          </thead>")
        sb.AppendLine("          <tbody id='visibleSatBody'></tbody>")
        sb.AppendLine("        </table>")
        sb.AppendLine("      </div>")
        sb.AppendLine("    </div>")

        ' END WRAPPER
        sb.AppendLine("  </div>")

        sb.AppendLine("</div>") ' END CENTER PANEL


        ' === RIGHT PANEL ===
        sb.AppendLine("<div class='panel'>")

        sb.AppendLine("<style>")

        ' === FORCE ALL BUTTONS TO BE IDENTICAL ===
        sb.AppendLine("  button, .btn, .btn-primary, .btn-danger, .btn-small {")
        sb.AppendLine("    width: 100% !important;")
        sb.AppendLine("    padding: 8px 0 !important;")
        sb.AppendLine("    margin-top: 6px !important;")
        sb.AppendLine("    background-color: #1a1f24 !important;")   ' ACU dark grey
        sb.AppendLine("    color: #e0e0e0 !important;")             ' Light text
        sb.AppendLine("    border: 1px solid #3a3f45 !important;")  ' Industrial border
        sb.AppendLine("    border-radius: 3px !important;")
        sb.AppendLine("    font-size: 14px !important;")
        sb.AppendLine("    font-weight: 600 !important;")
        sb.AppendLine("    cursor: pointer !important;")
        sb.AppendLine("    text-align: center !important;")
        sb.AppendLine("    box-shadow: none !important;")
        sb.AppendLine("    transition: background 0.15s ease, border 0.15s ease, box-shadow 0.15s ease !important;")
        sb.AppendLine("  }")

        ' === ACU GLOW ON HOVER (FOR ALL BUTTONS) ===
        sb.AppendLine("  button:hover, .btn:hover, .btn-primary:hover, .btn-danger:hover, .btn-small:hover {")
        sb.AppendLine("    background-color: #2a3138 !important;")
        sb.AppendLine("    border-color: #4a5158 !important;")
        sb.AppendLine("    box-shadow: 0 0 6px #4a5158 !important;")   ' Glow effect
        sb.AppendLine("  }")

        sb.AppendLine("</style>")





        ' MANUAL POINT

        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>Manual Point</div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Az/X Vel</div><input class='input-small' id='mp_xvel' type='number' step='any' value='10'></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>El/Y Vel</div><input class='input-small' id='mp_yvel' type='number' step='any' value='10'></div>")

        sb.AppendLine("    <div class='field-row'><div class='field-label'>Az Pos</div><input class='input-small' id='mp_azpos' type='number' step='0.1' value='0.0'></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>El Pos</div><input class='input-small' id='mp_elpos' type='number' step='0.1' value='0.0'></div>")
        sb.AppendLine("    <button class='btn btn-primary' style='width:100%; margin-top:6px;' id='btn_point_azel'>POINT (Az/El)</button>")

        sb.AppendLine("    <div class='field-row' style='margin-top:10px;'><div class='field-label'>X Pos</div><input class='input-small' id='mp_xpos' type='number' step='0.1' value='0.0'></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Y Pos</div><input class='input-small' id='mp_ypos' type='number' step='0.1' value='0.0'></div>")

        sb.AppendLine("    <button class='btn btn-primary' style='width:100%; margin-top:6px;' id='btn_point_xy'>POINT (X/Y)</button>")

        sb.AppendLine("  </div>")

        ' OFFSETS
        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>Az/El Offsets</div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>Az Offset</div><input class='input-small' id='off_az_input' type='number' step='0.1'value='0.0'></div>")
        sb.AppendLine("    <div class='field-row'><div class='field-label'>El Offset</div><input class='input-small' id='off_el_input' type='number' step='0.1'value='0.0'></div>")
        sb.AppendLine("    <button class='btn btn-primary' style='width:100%; margin-top:6px;' id='btn_apply_offsets'>APPLY</button>")
        sb.AppendLine("  </div>")

        ' CONTROLS GRID
        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>Controls</div>")
        sb.AppendLine("    <div class='right-grid'>")
        sb.AppendLine("      <button class='btn' id='btn_log_start'>Log Start</button>")
        sb.AppendLine("      <button class='btn' id='btn_log_stop'>Log Stop</button>")
        sb.AppendLine("      <button class='btn btn-danger' id='btn_stow'>Stow</button>")
        sb.AppendLine("      <button class='btn btn-danger' id='btn_suntrack'>Sun Track</button>")
        sb.AppendLine("    </div>")
        sb.AppendLine("    <button class='btn' style='width:100%; margin-top:8px;' id='btn_standby'>Standby</button>")
        sb.AppendLine("  </div>")

        ' TLE UPLOAD
        sb.AppendLine("  <div class='section'>")
        sb.AppendLine("    <div class='panel-title'>TLE Upload</div>")
        sb.AppendLine("    <input type='file' id='tleFile' accept='.txt,.tle' style='width:100%; margin-bottom:6px;' class='input-small'>")
        sb.AppendLine("    <button class='btn btn-primary' style='width:100%; margin-top:4px;' id='btn_upload_tle'>Upload TLE</button>")
        sb.AppendLine("    <button class='btn' id='btn_load_tle'>Load TLE from ACU</button>")

        sb.AppendLine("  </div>")

        sb.AppendLine("</div>") ' END RIGHT PANEL

        ' === JAVASCRIPT BLOCK ===
        sb.AppendLine("<script>")


        ' === COUNTDOWN FORMATTER ===
        sb.AppendLine("function formatCountdown(sec) {")
        sb.AppendLine("  if (!sec || sec <= 0) return '00:00:00';")
        sb.AppendLine("  const h = Math.floor(sec / 3600);")
        sb.AppendLine("  const m = Math.floor((sec % 3600) / 60);")
        sb.AppendLine("  const s = Math.floor(sec % 60);")
        sb.AppendLine("  return `${h.toString().padStart(2,'0')}:${m.toString().padStart(2,'0')}:${s.toString().padStart(2,'0')}`;")
        sb.AppendLine("}")

        ' === UTC FORMATTER ===
        sb.AppendLine("function formatUtc(ts) {")
        sb.AppendLine("  if (!ts) return '';")
        sb.AppendLine("  const d = new Date(ts);")
        sb.AppendLine("  return d.toLocaleString('en-US', { timeZone: 'UTC' });")
        sb.AppendLine("}")

        ' === FETCH SATELLITE TABLES ===
        sb.AppendLine("async function fetchSatellites() {")
        sb.AppendLine("  try {")
        sb.AppendLine("    const res = await fetch('/visible-satellites');")
        sb.AppendLine("    const sats = await res.json();")

        sb.AppendLine("    const libBody = document.getElementById('satLibraryBody');")
        sb.AppendLine("    const visBody = document.getElementById('visibleSatBody');")
        sb.AppendLine("    libBody.innerHTML = '';")
        sb.AppendLine("    visBody.innerHTML = '';")

        ' === LIBRARY TABLE ===
        sb.AppendLine("    sats.library.forEach(s => {")
        sb.AppendLine("      const row = `<tr>")
        sb.AppendLine("        <td>${s.name}</td>")
        sb.AppendLine("        <td>${s.norad}</td>")
        sb.AppendLine("        <td>${formatUtc(s.aos)}</td>")
        sb.AppendLine("        <td>${formatUtc(s.los)}</td>")
        sb.AppendLine("        <td>${formatCountdown(s.UntilAOS)}</td>")
        sb.AppendLine("        <td>${s.elCurrent}</td>")
        sb.AppendLine("        <td>${s.elMax}</td>")
        sb.AppendLine("      </tr>`;")
        sb.AppendLine("      libBody.insertAdjacentHTML('beforeend', row);")
        sb.AppendLine("    });")

        ' === VISIBLE TABLE ===
        sb.AppendLine("    sats.visible.forEach(s => {")
        sb.AppendLine("      const row = `<tr>")
        sb.AppendLine("        <td>${s.name}</td>")
        sb.AppendLine("        <td>${s.norad}</td>")
        sb.AppendLine("        <td>${formatUtc(s.aos)}</td>")
        sb.AppendLine("        <td>${formatUtc(s.los)}</td>")
        sb.AppendLine("        <td>${formatCountdown(s.UntilLOS)}</td>")
        sb.AppendLine("        <td>${s.elCurrent}</td>")
        sb.AppendLine("        <td>${s.elMax}</td>")
        sb.AppendLine("        <td><button onclick=""selectSatellite('${s.name}', this.closest('tr'))"">SELECT</button></td>")
        sb.AppendLine("      </tr>`;")
        sb.AppendLine("      visBody.insertAdjacentHTML('beforeend', row);")
        sb.AppendLine("    });")

        sb.AppendLine("  } catch (e) { console.error('Satellite fetch failed', e); }")
        sb.AppendLine("}")


        ' === UTC CLOCK ===
        sb.AppendLine("function updateClock() {")
        sb.AppendLine("  const now = new Date();")
        sb.AppendLine("  document.getElementById('utcClock').textContent = now.toUTCString().split(' ')[4];")
        sb.AppendLine("}")
        sb.AppendLine("setInterval(updateClock, 1000); updateClock();")

        ' === FETCH STATUS ===
        sb.AppendLine("async function fetchStatus() {")
        sb.AppendLine("  try {")
        sb.AppendLine("    const res = await fetch('/status');")
        sb.AppendLine("    const data = await res.json();")

        ' CONNECTIONS
        sb.AppendLine("    document.getElementById('conn_smlc').textContent = data.connections.smlc;")
        sb.AppendLine("    document.getElementById('conn_modem').textContent = data.connections.modem;")
        sb.AppendLine("    document.getElementById('conn_smlc').textContent = data.connections.smlc;")
        sb.AppendLine("    document.getElementById('conn_gps').textContent = data.connections.gps;")

        ' SYSTEM STATUS
        sb.AppendLine("    document.getElementById('sys_xpos').textContent = data.system.xPos;")
        sb.AppendLine("    document.getElementById('sys_xerr').textContent = data.system.xErr;")
        sb.AppendLine("    document.getElementById('sys_ypos').textContent = data.system.yPos;")
        sb.AppendLine("    document.getElementById('sys_yerr').textContent = data.system.yErr;")
        sb.AppendLine("    document.getElementById('sys_xvel').textContent = data.system.xVel;")
        sb.AppendLine("    document.getElementById('sys_yvel').textContent = data.system.yVel;")
        sb.AppendLine("    document.getElementById('sys_mode').textContent = data.system.mode;")
        sb.AppendLine("    document.getElementById('sys_status').textContent = data.system.status;")
        sb.AppendLine("    document.getElementById('sys_error').textContent = data.system.error;")

        ' ACU COMMAND
        sb.AppendLine("    document.getElementById('cmd_azpos').textContent = data.command.azPos;")
        sb.AppendLine("    document.getElementById('cmd_elpos').textContent = data.command.elPos;")
        sb.AppendLine("    document.getElementById('cmd_xpos').textContent = data.command.xPos;")
        sb.AppendLine("    document.getElementById('cmd_xvel').textContent = data.command.xVel;")
        sb.AppendLine("    document.getElementById('cmd_ypos').textContent = data.command.yPos;")
        sb.AppendLine("    document.getElementById('cmd_yvel').textContent = data.command.yVel;")

        ' LOCATION
        sb.AppendLine("    document.getElementById('loc_lon').textContent = data.location.lon;")
        sb.AppendLine("    document.getElementById('loc_lat').textContent = data.location.lat;")
        sb.AppendLine("    document.getElementById('loc_alt').textContent = data.location.alt;")

        ' OFFSETS
        sb.AppendLine("    document.getElementById('off_yaw').textContent = data.offsets.yaw;")
        sb.AppendLine("    document.getElementById('off_pitch').textContent = data.offsets.pitch;")
        sb.AppendLine("    document.getElementById('off_roll').textContent = data.offsets.roll;")
        sb.AppendLine("    document.getElementById('off_az').textContent = data.offsets.az;")
        sb.AppendLine("    document.getElementById('off_el').textContent = data.offsets.el;")

        sb.AppendLine("  } catch (e) { console.error('Status fetch failed', e); }")
        sb.AppendLine("}")

        ' === FETCH SATELLITE TABLES ===
        sb.AppendLine("async function fetchSatellites() {")
        sb.AppendLine("  try {")
        sb.AppendLine("    const res = await fetch('/visible-satellites');")
        sb.AppendLine("    const sats = await res.json();")

        ' >>> THESE 4 LINES ARE REQUIRED <<<
        sb.AppendLine("    const libBody = document.getElementById('satLibraryBody');")
        sb.AppendLine("    const visBody = document.getElementById('visibleSatBody');")
        sb.AppendLine("    libBody.innerHTML = '';")
        sb.AppendLine("    visBody.innerHTML = '';")

        ' SATELLITE LIBRARY
        sb.AppendLine("    sats.library.forEach(s => {")
        sb.AppendLine("      const libRow = `<tr>")
        sb.AppendLine("        <td>${s.name}</td>")
        sb.AppendLine("        <td>${s.norad}</td>")
        sb.AppendLine("        <td>${formatUtc(s.aos)}</td>")
        sb.AppendLine("        <td>${formatUtc(s.los)}</td>")
        sb.AppendLine("        <td>${formatCountdown(s.UntilAOS)}</td>")
        sb.AppendLine("        <td>${s.elCurrent}</td>")
        sb.AppendLine("        <td>${s.elMax}</td>")
        sb.AppendLine("      </tr>`;")
        sb.AppendLine("      libBody.insertAdjacentHTML('beforeend', libRow);")
        sb.AppendLine("    });")

        ' VISIBLE SATELLITES
        sb.AppendLine("    sats.visible.forEach(s => {")
        sb.AppendLine("      const visRow = `<tr>")
        sb.AppendLine("        <td>${s.name}</td>")
        sb.AppendLine("        <td>${s.norad}</td>")
        sb.AppendLine("        <td>${formatUtc(s.aos)}</td>")
        sb.AppendLine("        <td>${formatUtc(s.los)}</td>")
        sb.AppendLine("        <td>${formatCountdown(s.UntilLOS)}</td>")
        sb.AppendLine("        <td>${s.elCurrent}</td>")
        sb.AppendLine("        <td>${s.elMax}</td>")
        sb.AppendLine("        <td><button onclick='selectSatellite(""${s.name}"", this.closest(""tr""))'>SELECT</button></td>")
        sb.AppendLine("      </tr>`;")
        sb.AppendLine("      visBody.insertAdjacentHTML('beforeend', visRow);")
        sb.AppendLine("    });")

        sb.AppendLine("  } catch (e) { console.error('Satellite fetch failed', e); }")
        sb.AppendLine("}")
        ' === TLE UPLOAD HANDLER ===
        sb.AppendLine("document.getElementById('btn_upload_tle').onclick = async () => {")
        sb.AppendLine("    const file = document.getElementById('tleFile').files[0];")
        sb.AppendLine("    if (!file) { alert('Select a TLE file first.'); return; }")
        sb.AppendLine("")
        sb.AppendLine("    const text = await file.text();")
        sb.AppendLine("")
        sb.AppendLine("    try {")
        sb.AppendLine("        const resp = await fetch('/upload-tle', {")
        sb.AppendLine("            method: 'POST',")
        sb.AppendLine("            headers: { 'Content-Type': 'text/plain' },")
        sb.AppendLine("            body: text")
        sb.AppendLine("        });")
        sb.AppendLine("")
        sb.AppendLine("        if (!resp.ok) {")
        sb.AppendLine("            alert('Upload failed: ' + resp.status);")
        sb.AppendLine("            return;")
        sb.AppendLine("        }")
        sb.AppendLine("")
        sb.AppendLine("        alert('TLE uploaded. ACU catalog replaced.');")
        sb.AppendLine("")
        sb.AppendLine("        fetchSatellites();")
        sb.AppendLine("")
        sb.AppendLine("    } catch (err) {")
        sb.AppendLine("        alert('Error uploading TLE: ' + err);")
        sb.AppendLine("    }")
        sb.AppendLine("};")

        sb.AppendLine("document.getElementById('btn_load_tle').onclick = async () => {")
        sb.AppendLine("    const resp = await fetch('/load-tle');")
        sb.AppendLine("    if (!resp.ok) { alert('Failed to load TLE from ACU'); return; }")
        sb.AppendLine("    alert('TLE loaded from ACU');")
        sb.AppendLine("    fetchSatellites();")
        sb.AppendLine("};")



        ' === SELECT SATELLITE ===
        sb.AppendLine("function selectSatellite(name, row) {")
        sb.AppendLine("  fetch('/select-satellite?sat=' + encodeURIComponent(name))")
        sb.AppendLine("    .then(() => {")
        sb.AppendLine("      document.querySelectorAll('#visibleSatBody tr').forEach(r => r.classList.remove('selected'));")
        sb.AppendLine("      if (row) row.classList.add('selected');")
        sb.AppendLine("      const sel = document.getElementById('selectedName');")
        sb.AppendLine("      if (sel) sel.textContent = name;")
        sb.AppendLine("    });")
        sb.AppendLine("}")

        sb.AppendLine("async function fetchNextSatellite() {")
        sb.AppendLine("  try {")
        sb.AppendLine("    const resp = await fetch('/next-satellite');")
        sb.AppendLine("    const data = await resp.json();")
        sb.AppendLine("    const el = document.getElementById('nextName');")
        sb.AppendLine("    if (el) el.textContent = data.name || '';")
        sb.AppendLine("  } catch (e) {")
        sb.AppendLine("    console.error('next-satellite error', e);")
        sb.AppendLine("  }")
        sb.AppendLine("}")




        ' === TLE UPLOAD ===
        sb.AppendLine("document.getElementById('btn_upload_tle').onclick = async () => {")
        sb.AppendLine("  const fileInput = document.getElementById('tleFile');")
        sb.AppendLine("  if (!fileInput.files.length) { alert('Please select a TLE file first.'); return; }")
        sb.AppendLine("  const file = fileInput.files[0];")
        sb.AppendLine("  const text = await file.text();")
        sb.AppendLine("  await fetch('/upload-tle', { method:'POST', headers:{'Content-Type':'text/plain'}, body:text });")
        sb.AppendLine("  alert('TLE uploaded successfully.');")
        sb.AppendLine("};")

        ' === CONTROL BUTTONS ===
        sb.AppendLine("document.getElementById('btn_point_azel').onclick = () => {")
        sb.AppendLine("  fetch('/point-azel', { method:'POST', headers:{'Content-Type':'application/json'},")
        sb.AppendLine("    body: JSON.stringify({ az: mp_azpos.value, el: mp_elpos.value, xVel: mp_xvel.value, yVel: mp_yvel.value  }) });")
        sb.AppendLine("};")

        sb.AppendLine("document.getElementById('btn_point_xy').onclick = () => {")
        sb.AppendLine("  fetch('/point-xy', { method:'POST', headers:{'Content-Type':'application/json'},")
        sb.AppendLine("    body: JSON.stringify({ x: mp_xpos.value, y: mp_ypos.value, xVel: mp_xvel.value, yVel: mp_yvel.value }) });")
        sb.AppendLine("};")

        sb.AppendLine("document.getElementById('btn_apply_offsets').onclick = () => {")
        sb.AppendLine("  fetch('/apply-offsets', { method:'POST', headers:{'Content-Type':'application/json'},")
        sb.AppendLine("    body: JSON.stringify({ az: off_az_input.value, el: off_el_input.value }) });")
        sb.AppendLine("};")

        sb.AppendLine("document.getElementById('btn_log_start').onclick = () => fetch('/log/start');")
        sb.AppendLine("document.getElementById('btn_log_stop').onclick = () => fetch('/log/stop');")
        sb.AppendLine("document.getElementById('btn_stow').onclick = () => fetch('/stow');")

        sb.AppendLine("document.getElementById('btn_suntrack').onclick = () => {")
        sb.AppendLine(" fetch('/sun', { method:'POST', headers:{'Content-Type':'application/json'},")
        sb.AppendLine("    body: JSON.stringify({cmd: 'SUN'}) });")
        sb.AppendLine("};")

        sb.AppendLine("document.getElementById('btn_stow').onclick = () => {")
        sb.AppendLine(" fetch('/stow', { method:'POST', headers:{'Content-Type':'application/json'},")
        sb.AppendLine("    body: JSON.stringify({cmd: 'STOW'}) });")
        sb.AppendLine("};")

        sb.AppendLine("document.getElementById('btn_standby').onclick = () => {")
        sb.AppendLine(" fetch('/standby', { method:'POST', headers:{'Content-Type':'application/json'},")
        sb.AppendLine("    body: JSON.stringify({cmd: 'STBY'}) });")
        sb.AppendLine("};")

        ' === REFRESH LOOP ===
        sb.AppendLine("setInterval(() => { fetchStatus(); fetchSatellites(); fetchNextSatellite(); }, 1500);")
        sb.AppendLine("fetchStatus(); fetchSatellites(); fetchNextSatellite();")

        sb.AppendLine("</script>")

        ' === END LAYOUT ===
        sb.AppendLine("</div>") ' END acu-layout

        ' === END BODY/HTML ===
        sb.AppendLine("</body>")
        sb.AppendLine("</html>")

        Return sb.ToString()
    End Function

End Class
