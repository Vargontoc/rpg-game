package es.vargontoc.game.core.domain.typos;

import org.json.JSONException;
import org.json.JSONObject;

public class Position3D extends Position {
    
    private float z;

    public Position3D() {
        this(0f, 0f, 0f);
    }

    public Position3D(float value) {
        this(value, value, value);
    }

    public Position3D(float x, float y, float z) {
        super(x, y);
        this.z = z;
    }

    @Override
    public JSONObject toJson() throws JSONException {
        JSONObject json = super.toJson();
        json.put("z", z);
        return json;
    }

    @Override
    public void fromJson(JSONObject node) throws JSONException {
        super.fromJson(node);
        z = (float) node.getDouble("z");
    }

}
