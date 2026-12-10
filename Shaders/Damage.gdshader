shader_type canvas_item;

//uniform vec4 redColor = vec4(4, 1.2, 1, 1);
uniform bool isActive = true;

float getValueFloat(vec2 uv) {
	float avg = sqrt(pow(uv.x, 2) + pow(uv.y, 2));
	//float avg = (uv.x + uv.y) / 2.0;
	float value = pow(avg - sqrt(0.5), 2);
	return value;
}

void fragment() {
	float redValue = getValueFloat(SCREEN_UV);
    //if (isActive == true) {
        //COLOR *= vec4(redValue, 1, 1, 1);
	    //}
	//COLOR *= vec4(redValue, 1, 1, 1);
	COLOR = vec4(redValue, 1, 1, 1);
}
// Vignette