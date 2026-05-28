# api_flask.py
from flask import Flask, request, jsonify
import joblib
import re
import string
import pandas as pd

app = Flask(__name__)

model = joblib.load("../models/model_lang_final.pkl")
vectorizer = joblib.load("../models/vectorizer_final.pkl")

df_full = pd.read_csv('../data/TextLanguage2.csv')

def preprocess(text: str) -> str:
    text = text.lower()
    st = '❯\xa0—«»'
    text = re.sub(rf"[{re.escape(string.punctuation + st)}]", ' ', text)
    text = re.sub(r'\d+', ' ', text)
    text = re.sub(r'\s+', ' ', text).strip()
    return text

@app.route('/predict', methods=['POST'])
def predict():
    data = request.get_json()
    if 'text' not in data:
        return jsonify({"error": "нет поля text"}), 400
    raw_text = data['text']
    if raw_text == "":
        return jsonify({"error": "Текст не должен быть пустой"}), 400
    cleaned = preprocess(raw_text)
    if not cleaned:
        return jsonify({"error": "Текст пустой после предпроцессинга"}), 400
    X = vectorizer.transform([cleaned])
    proba = model.predict_proba(X)[0]
    pred_idx = proba.argmax()
    language = model.classes_[pred_idx]
    return jsonify({
        "language": language,
    })
@app.route('/text', methods=['GET'])
def text_statistics():
    if df_full.empty:
        return jsonify({"error": "Dataset not available"}), 500
    lang_param = request.args.get('lang', None)
    if lang_param:
        filtered = df_full[df_full['Language'] == lang_param]
        if filtered.empty:
            return jsonify({"error": "Язык не найден"}), 400
        total = len(filtered)
        avg_len = df_full['Text'].str.len().mean()
        lang_counts = {lang_param: total}
        result = {
            "total_texts": total,
            "average_length": round(avg_len, 2),
            "language_counts": lang_counts
        }
    else:
        total = len(df_full)
        avg_len = df_full['Text'].str.len().mean()
        lang_counts = df_full['Language'].value_counts().to_dict()
        result = {
            "total_texts": total,
            "average_length": round(avg_len, 2),
            "language_counts": lang_counts
        }
    return jsonify(result)


if __name__ == '__main__':
    app.run(host='127.0.0.1', port=5004)