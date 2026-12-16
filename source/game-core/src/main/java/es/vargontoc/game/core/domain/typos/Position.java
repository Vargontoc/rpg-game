package es.vargontoc.game.core.domain.typos;

import org.json.JSONException;
import org.json.JSONObject;

import es.vargontoc.game.core.domain.contracts.GameSerialize;


/**
 * Representa la posición de un objeto del juego
 * Position
 */
public class Position implements GameSerialize {
    
    public static final Position ZERO = new Position();

    private float x;
    private float y;

    public Position() {
        this(0, 0);
    }

    public Position(float value) {
        this(value, value);
    }

    public Position(float x, float y) {
        this.x = x;
        this.y = y;
    }

    @Override
    public JSONObject toJson() throws JSONException  {
        JSONObject json = new JSONObject();
        json.put("x", x);
        json.put("y", y);

        
        return json;

    }

    @Override
    public void fromJson(JSONObject node) throws JSONException {
        x = (float) node.getDouble("x");
        y = (float) node.getDouble("y");
    }
}
