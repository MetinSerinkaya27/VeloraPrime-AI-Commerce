from fastapi import FastAPI, UploadFile, File, HTTPException
from pydantic import BaseModel
from sentence_transformers import SentenceTransformer
from PIL import Image
import io
import uvicorn

app = FastAPI()

# CLIP Modeli: Hem metin hem görseli anlayan tek devasa beyin
print("--- CLIP Modeli Yükleniyor... ---")
model = SentenceTransformer('clip-ViT-B-32')
print("--- Model Hazır! 👁️🧠 ---")

class TextRequest(BaseModel):
    text: str

@app.post("/vectorize")
async def vectorize_text(request: TextRequest):
    # Metni 512 boyutlu vektöre çevirir
    embedding = model.encode(request.text)
    return {"vector": embedding.tolist()}


@app.post("/vectorize-image")
async def vectorize_image(file: UploadFile = File(...)):
    try:
        image_data = await file.read()
        img = Image.open(io.BytesIO(image_data))
        # Resmi 512 boyutlu vektöre çevirir
        embedding = model.encode(img)
        return {"vector": embedding.tolist()}
    except Exception as e:
        raise HTTPException(status_code=400, detail=str(e))

if __name__ == "__main__":
    uvicorn.run(app, host="127.0.0.1", port=8000)