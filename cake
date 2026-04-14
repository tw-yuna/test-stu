<!DOCTYPE html>
<html lang="zh-TW">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Cake Entropy & Value Analyst</title>
    <style>
        :root { --primary: #2c3e50; --accent: #e74c3c; --bg: #f4f7f6; }
        body { font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif; background: var(--bg); color: var(--primary); display: flex; justify-content: center; padding: 20px; }
        .card { background: white; padding: 30px; border-radius: 12px; box-shadow: 0 10px 25px rgba(0,0,0,0.1); width: 100%; max-width: 450px; }
        h2 { text-align: center; margin-bottom: 20px; border-bottom: 2px solid var(--bg); padding-bottom: 10px; }
        .input-group { margin-bottom: 15px; }
        label { display: block; margin-bottom: 5px; font-weight: bold; font-size: 0.9em; }
        input[type="text"], input[type="number"], select { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 6px; box-sizing: border-box; }
        .checklist { background: #f9f9f9; padding: 15px; border-radius: 8px; margin: 20px 0; }
        .check-item { display: flex; align-items: center; margin-bottom: 10px; cursor: pointer; }
        .check-item input { margin-right: 10px; width: 18px; height: 18px; }
        button { width: 100%; padding: 12px; background: var(--primary); color: white; border: none; border-radius: 6px; font-size: 1em; cursor: pointer; transition: 0.3s; }
        button:hover { background: #34495e; }
        #result { margin-top: 25px; padding: 15px; border-radius: 8px; display: none; line-height: 1.6; }
        .status-badge { display: inline-block; padding: 4px 12px; border-radius: 20px; font-weight: bold; font-size: 0.8em; margin-bottom: 10px; }
        .peak { background: #d4edda; color: #155724; }
        .decay { background: #fff3cd; color: #856404; }
        .danger { background: #f8d7da; color: #721c24; }
    </style>
</head>
<body>

<div class="card">
    <h2>🍰 蛋糕實質價值分析儀</h2>
    
    <div class="input-group">
        <label>品牌/店名</label>
        <input type="text" id="brand" placeholder="例如：食芋堂">
    </div>

    <div class="input-group">
        <label>標價 (TWD)</label>
        <input type="number" id="price" value="1200">
    </div>

    <div class="input-group">
        <label>行銷溢價權重 (Premium)</label>
        <select id="premium">
            <option value="1.0">1.0 (實力老店 / 無廣告)</option>
            <option value="1.2" selected>1.2 (標準品牌 / 中度行銷)</option>
            <option value="1.5">1.5 (網紅名店 / 重度廣告)</option>
        </select>
    </div>

    <div class="checklist">
        <label>🔍 物理指標觀察 (熵增檢測)</label>
        <label class="check-item"><input type="checkbox" class="obs" value="1.0"> 奶油紋路圓滑 (結構微衰)</label>
        <label class="check-item"><input type="checkbox" class="obs" value="1.5"> 水果萎縮/滲汁 (水分流失)</label>
        <label class="check-item"><input type="checkbox" class="obs" value="2.5"> 底部明顯出水 (結構崩解)</label>
        <label class="check-item"><input type="checkbox" class="obs" value="4.0"> 冰箱異味 (環境熵交換)</label>
    </div>

    <button onclick="calculate()">執行工程評估</button>

    <div id="result"></div>
</div>

<script>
    function calculate() {
        const price = parseFloat(document.getElementById('price').value);
        const premium = parseFloat(document.getElementById('premium').value);
        const checkboxes = document.querySelectorAll('.obs');
        
        let decayScore = 0;
        checkboxes.forEach(cb => { if(cb.checked) decayScore += parseFloat(cb.value); });

        let rate = 1.0;
        let statusClass = 'peak';
        let note = "巔峰期：結構有序，建議入手。";

        if (decayScore >= 5.0) {
            rate = 0.7; statusClass = 'danger';
            note = "7 折狀態：高度熵增，價值嚴重受損。";
        } else if (decayScore >= 1.5) {
            rate = 0.8; statusClass = 'decay';
            note = "8 折狀態：風味擴散，口感非巔峰。";
        }

        const retailPrice = price * rate;
        const intrinsicValue = retailPrice / premium;

        const resultDiv = document.getElementById('result');
        resultDiv.style.display = 'block';
        resultDiv.style.backgroundColor = (statusClass === 'peak') ? '#eefaf0' : (statusClass === 'decay' ? '#fffdf5' : '#fff5f6');
        
        resultDiv.innerHTML = `
            <div class="status-badge ${statusClass}">${note.split('：')[0]}</div>
            <div><strong>標價折算：</strong>$${retailPrice.toFixed(0)} (${(rate*10).toFixed(1)}折)</div>
            <div style="color: var(--accent); font-weight: bold; font-size: 1.2em; margin-top: 10px;">
                💡 實質價值：$${intrinsicValue.toFixed(0)}
            </div>
            <p style="font-size: 0.85em; color: #666; margin-top: 10px;">
                ${note}<br>註：實質價值已扣除廣告溢價係數 (${premium}x)。
            </p>
        `;
    }
</script>

</body>
</html>
