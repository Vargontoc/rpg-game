package es.vargontoc.game.core.domain.contracts;

import org.json.JSONException;
import org.json.JSONObject;

public interface GameSerialize {
    
    JSONObject toJson() throws JSONException;

    void fromJson(JSONObject node) throws JSONException;
}
