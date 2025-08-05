from fastapi import FastAPI, File, UploadFile, Form
from fastapi.responses import StreamingResponse
import cv2
import numpy as np
from io import BytesIO

app = FastAPI()

@app.post("/fit-shirt/")
async def fit_shirt_to_person(
    person_image: UploadFile = File(...),
    shirt_image: UploadFile = File(...),
    alpha: float = Form(0.7),
    beta: float = Form(0.3)
):
    person_data = await person_image.read()
    shirt_data = await shirt_image.read()
    
    np_person = np.frombuffer(person_data, np.uint8)
    np_shirt = np.frombuffer(shirt_data, np.uint8)
    
    person_img = cv2.imdecode(np_person, cv2.IMREAD_COLOR)
    shirt_img = cv2.imdecode(np_shirt, cv2.IMREAD_COLOR)
    
    # Define the torso region (adjust these values based on your images)
    torso_top = int(person_img.shape[0] * 0.4)  # 40% from the top
    torso_bottom = int(person_img.shape[0] * 0.95)  # 90% from the top
    torso_height = torso_bottom - torso_top
    torso_width = int(person_img.shape[1] * 1.3)  # Increase the width to 130% of person's width

    # Resize shirt image to fit within the torso region while maintaining aspect ratio
    shirt_height, shirt_width, _ = shirt_img.shape
    scale = min(torso_width / shirt_width, torso_height / shirt_height)
    new_shirt_width = int(shirt_width * scale + 100)
    new_shirt_height = int(shirt_height * scale)

    shirt_img_resized = cv2.resize(shirt_img, (new_shirt_width, new_shirt_height))

    # Calculate the position to place the shirt image
    x_offset = (person_img.shape[1] - new_shirt_width) // 2
    y_offset = int(torso_top * 1.1)  # Adjust the vertical position downward slightly

    # Create a mask for the shirt
    shirt_gray = cv2.cvtColor(shirt_img_resized, cv2.COLOR_BGR2GRAY)
    _, mask = cv2.threshold(shirt_gray, 1, 255, cv2.THRESH_BINARY)

    # Create an all white image for the seamlessClone mask
    mask_clone = np.full(shirt_img_resized.shape, 255, shirt_img_resized.dtype)

    # Center for seamlessClone
    center = (x_offset + new_shirt_width // 2, y_offset + new_shirt_height // 2)

    # Use seamlessClone for a better blending
    blended_img = cv2.seamlessClone(shirt_img_resized, person_img, mask_clone, center, cv2.NORMAL_CLONE)

    # Encode result image to JPEG format
    _, img_encoded = cv2.imencode('.jpg', blended_img)
    
    # Return the result as a streaming response
    return StreamingResponse(BytesIO(img_encoded.tobytes()), media_type="image/jpeg")

if __name__ == "__main__":
    import uvicorn
    uvicorn.run(app, host="0.0.0.0", port=8000)
